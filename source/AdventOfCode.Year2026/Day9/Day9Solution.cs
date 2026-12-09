// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;
using CommunityToolkit.HighPerformance;

[Problem(2026, 9, "Peaceful Parlor")]
public sealed partial class Day9Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var grid = input.AsSpan2D();

        bool changed;
        do
        {
            changed = false;
            for (var y = 0; y < grid.Height; y++)
            {
                for (var x = 0; x < grid.Width; x++)
                {
                    if (grid[y, x] != '.')
                    {
                        continue;
                    }

                    var trace = DeduceTrace(grid, x, y);
                    if (trace != '.')
                    {
                        grid[y, x] = trace;
                        changed = true;
                    }
                }
            }
        }
        while (changed);

        return GetPrintTime(grid);
    }

    public object? PartTwo(string input)
    {
        return null;
    }

    private static char DeduceTrace(ReadOnlySpan2D<char> grid, int x, int y)
    {
        var up = GetNeighborConnection(grid, x, y - 1, "|F7");
        var right = GetNeighborConnection(grid, x + 1, y, "-7J");
        var down = GetNeighborConnection(grid, x, y + 1, "|LJ");
        var left = GetNeighborConnection(grid, x - 1, y, "-FL");

        ReadOnlySpan<char> traces = "|-F7LJ";
        var result = '.';
        foreach (var trace in traces)
        {
            if (!MatchesConnection(up, trace is '|' or 'L' or 'J') ||
                !MatchesConnection(right, trace is '-' or 'F' or 'L') ||
                !MatchesConnection(down, trace is '|' or 'F' or '7') ||
                !MatchesConnection(left, trace is '-' or '7' or 'J'))
            {
                continue;
            }

            if (result != '.')
            {
                return '.';
            }

            result = trace;
        }

        return result;

        static bool? GetNeighborConnection(ReadOnlySpan2D<char> grid, int x, int y, ReadOnlySpan<char> connectingTraces)
        {
            if (x < 0 || x >= grid.Width || y < 0 || y >= grid.Height)
            {
                return false;
            }

            var neighbor = grid[y, x];
            return neighbor == '.' ? null : connectingTraces.Contains(neighbor);
        }

        static bool MatchesConnection(bool? neighborConnection, bool connects) => neighborConnection is null || neighborConnection.Value == connects;
    }

    private static long GetPrintTime(ReadOnlySpan2D<char> grid)
    {
        long printTime = 0;
        for (var y = 0; y < grid.Height; y++)
        {
            for (var x = 0; x < grid.Width; x++)
            {
                var c = grid[y, x];
                var basePrintTime = c switch
                {
                    '|' => 2,
                    '-' => 3,
                    'F' => 5,
                    '7' => 7,
                    'L' => 11,
                    'J' => 13,
                    _ => 0
                };

                if (basePrintTime == 0)
                {
                    continue;
                }

                var positionFactor = 1L + y + (1000L * x);
                printTime += basePrintTime * positionFactor;
            }
        }

        return printTime;
    }
}
