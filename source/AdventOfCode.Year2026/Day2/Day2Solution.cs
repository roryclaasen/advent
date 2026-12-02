// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using System;
using AdventOfCode.Problem;

[Problem(2026, 2, "Fulminating Farmland")]
public sealed partial class Day2Solution : IProblemSolver
{
    private const string Colors = "roygbv";

    public object? PartOne(string input)
    {
        var current = 0;
        long distance = 0;

        foreach (var instruction in input)
        {
            var next = GetColorIndex(instruction);
            var step = GetDistance(current, next);

            distance += step;
            current = next;
        }

        return distance;
    }

    public object? PartTwo(string input)
    {
        var counts = new int[Colors.Length];
        foreach (var instruction in input)
        {
            counts[GetColorIndex(instruction)]++;
        }

        var current = 0;
        long distance = 0;

        for (var offset = 0; offset < Colors.Length; offset++)
        {
            var next = (Colors.Length - offset) % Colors.Length;
            if (counts[next] == 0)
            {
                continue;
            }

            var step = GetDistance(current, next);
            distance += step + ((counts[next] - 1L) * Colors.Length);
            current = next;
        }

        return distance;
    }

    private static int GetDistance(int current, int next)
    {
        var distance = next - current;
        return distance <= 0 ? distance + Colors.Length : distance;
    }

    private static int GetColorIndex(char color)
    {
        var index = Colors.IndexOf(color);
        if (index < 0)
        {
            throw new ArgumentException($"Unknown color '{color}'.", nameof(color));
        }

        return index;
    }
}
