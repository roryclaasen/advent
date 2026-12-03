// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using System.Collections.Immutable;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2026, 3, "Foggy Forest")]
public sealed partial class Day3Solution : IProblemSolver
{
    public object? PartOne(string input) => CountSquares(input, includeRotated: false);

    public object? PartTwo(string input) => CountSquares(input, includeRotated: true);

    private static long CountSquares(string input, bool includeRotated)
    {
        var (height, map, trees) = ParseInput(input);

        long total = 0;
        for (var i = 0; i < trees.Length; i++)
        {
            var (X, Y) = trees[i];
            for (var j = i + 1; j < trees.Length; j++)
            {
                var end = trees[j];
                var dx = end.X - X;
                var dy = end.Y - Y;

                if (!includeRotated && dy != 0)
                {
                    break;
                }

                if (dx <= 0 || X < dy || end.Y + dx >= height)
                {
                    continue;
                }

                if (map[Y + dx, X - dy] && map[end.Y + dx, end.X - dy])
                {
                    total++;
                }
            }
        }

        return total;
    }

    private static (int Height, bool[,] Grid, ImmutableArray<(int X, int Y)> Trees) ParseInput(string input)
    {
        var matrix = input.Lines().ToMatrixBool();
        var height = matrix.GetLength(0);
        var trees = matrix.FindAll();
        return (height, matrix, trees.ToImmutableArray());
    }
}
