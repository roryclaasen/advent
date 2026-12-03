// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using AdventOfCode.Problem;
using AdventOfCode.Shared;
using CommunityToolkit.HighPerformance;

[Problem(2026, 3, "Foggy Forest")]
public sealed partial class Day3Solution : IProblemSolver
{
    public object? PartOne(string input) => CountSquares(input, includeRotated: false);

    public object? PartTwo(string input) => CountSquares(input, includeRotated: true);

    private static long CountSquares(string input, bool includeRotated)
    {
        ReadOnlySpan2D<bool> map = input.Lines().ToMatrixBool();
        var trees = map.FindAll();

        long total = 0;
        for (var i = 0; i < trees.Count; i++)
        {
            var (X, Y) = trees[i];
            for (var j = i + 1; j < trees.Count; j++)
            {
                var end = trees[j];
                var dx = end.X - X;
                var dy = end.Y - Y;

                if (!includeRotated && dy != 0)
                {
                    break;
                }

                if (dx <= 0 || X < dy || end.Y + dx >= map.Height)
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
}
