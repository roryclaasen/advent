// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2025;

using System;
using System.Collections.Immutable;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2025, 9, "Movie Theater")]
public sealed partial class Day9Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var redTiles = ParseInput(input);

        var maxArea = 0L;
        foreach (var (point1, point2) in redTiles.Combinations(2))
        {
            long minX = Math.Min(point1.X, point2.X);
            long maxX = Math.Max(point1.X, point2.X);
            long minY = Math.Min(point1.Y, point2.Y);
            long maxY = Math.Max(point1.Y, point2.Y);

            if (minX == maxX || minY == maxY)
            {
                continue;
            }

            maxArea = Math.Max(maxArea, (maxX - minX + 1) * (maxY - minY + 1));
        }

        return maxArea;
    }

    public object? PartTwo(string input)
    {
        var redTiles = ParseInput(input);
        var polygon = new OrthogonalPolygon(redTiles.AsSpan());

        var maxArea = 0L;

        foreach (var (p1, p2) in redTiles.Combinations(2))
        {
            long minX = Math.Min(p1.X, p2.X);
            long maxX = Math.Max(p1.X, p2.X);
            long minY = Math.Min(p1.Y, p2.Y);
            long maxY = Math.Max(p1.Y, p2.Y);

            long area = (maxX - minX + 1) * (maxY - minY + 1);

            if (area > maxArea && polygon.ContainsRectangle(p1, p2))
            {
                maxArea = area;
            }
        }

        return maxArea;
    }

    private static ImmutableArray<IntVector2> ParseInput(string input)
    {
        var redTiles = ImmutableArray.CreateBuilder<IntVector2>();
        foreach (var line in input.EnumerateLines())
        {
            redTiles.Add(line.ToIntVector2());
        }

        return redTiles.ToImmutable();
    }
}
