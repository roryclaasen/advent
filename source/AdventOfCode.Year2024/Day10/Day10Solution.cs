// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2024;

using System.Collections.Generic;
using AdventOfCode.Problem;
using AdventOfCode.Shared;
using CommunityToolkit.HighPerformance;

[Problem(2024, 10, "Hoof It")]
public sealed partial class Day10Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var map = ParseInput(input);

        var total = 0;
        foreach (var cord in map.FindAll(static height => height == 0))
        {
            total += GetAllTrailHeads(map, 0, cord).Count;
        }

        return total;
    }

    public object? PartTwo(string input)
    {
        var map = ParseInput(input);

        var total = 0;
        foreach (var cord in map.FindAll(static height => height == 0))
        {
            total += GetAllDistinctTrailHeads(map, 0, cord);
        }

        return total;
    }

    private static HashSet<IntVector2> GetAllTrailHeads(ReadOnlySpan2D<int> map, int trailHeadToFind, IntVector2 cord)
    {
        if (trailHeadToFind != map[cord.Y, cord.X])
        {
            return [];
        }

        if (trailHeadToFind == 9)
        {
            return [cord];
        }

        var trailHeads = new HashSet<IntVector2>();
        var next = trailHeadToFind + 1;
        foreach (var (nx, ny) in cord.FourNeighbors())
        {
            if (nx >= 0 && nx < map.Width && ny >= 0 && ny < map.Height)
            {
                trailHeads.AddRange(GetAllTrailHeads(map, next, new IntVector2(nx, ny)));
            }
        }

        return trailHeads;
    }

    private static int GetAllDistinctTrailHeads(ReadOnlySpan2D<int> map, int trailHeadToFind, IntVector2 cord)
    {
        if (trailHeadToFind != map[cord.Y, cord.X])
        {
            return 0;
        }

        if (trailHeadToFind == 9)
        {
            return 1;
        }

        var trailHeads = 0;
        var next = trailHeadToFind + 1;
        foreach (var (nx, ny) in cord.FourNeighbors())
        {
            if (nx >= 0 && nx < map.Width && ny >= 0 && ny < map.Height)
            {
                trailHeads += GetAllDistinctTrailHeads(map, next, new IntVector2(nx, ny));
            }
        }

        return trailHeads;
    }

    private static ReadOnlySpan2D<int> ParseInput(string input) => input.Lines().ToMatrixInt();
}
