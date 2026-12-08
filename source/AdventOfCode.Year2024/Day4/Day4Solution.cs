// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2024;

using System;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;
using CommunityToolkit.HighPerformance;
using LinkDotNet.StringBuilder;

[Problem(2024, 4, "Ceres Search")]
public sealed partial class Day4Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        ReadOnlySpan<char> xMAS = "XMAS";
        var directions = (0, 0).EightNeighbors().ToArray();

        var grid = GetWordSearch(input);

        var total = 0;
        for (var y = 0; y < grid.Height; y++)
        {
            for (var x = 0; x < grid.Width; x++)
            {
                foreach (var (dx, dy) in directions)
                {
                    if (CheckWordMatch(xMAS, grid, x, y, dx, dy))
                    {
                        total++;
                    }
                }
            }
        }

        return total;
    }

    public object? PartTwo(string input)
    {
        ReadOnlySpan<char> x_MAS = "MAS";
        var directions = (0, 0).CornerNeighbors().ToArray();

        var grid = GetWordSearch(input);
        var total = 0;
        for (var y = 0; y < grid.Height; y++)
        {
            for (var x = 0; x < grid.Width; x++)
            {
                var matched = 0;
                foreach (var (dx, dy) in directions)
                {
                    if (CheckWordMatch(x_MAS, grid, x - dx, y - dy, dx, dy))
                    {
                        matched++;
                    }
                }

                if (matched >= 2)
                {
                    total++;
                }
            }
        }

        return total;
    }

    private static bool CheckWordMatch(ReadOnlySpan<char> word, ReadOnlySpan2D<char> grid, int x, int y, int dX, int dY)
    {
        using var sb = new ValueStringBuilder(word.Length);
        for (var i = 0; i < word.Length; i++)
        {
            if (y < 0 || y >= grid.Height || x < 0 || x >= grid.Width)
            {
                break;
            }

            sb.Append(grid[y, x]);
            x += dX;
            y += dY;
        }

        return sb.Equals(word);
    }

    private static ReadOnlySpan2D<char> GetWordSearch(string input)
        => input.Lines().Select(static l => l.ToUpperInvariant().ToCharArray()).ToArray().ToMatrix();
}
