// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015;

using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2015, 2, "I Was Told There Would Be No Math")]
public sealed partial class Day2Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var parsed = ParseInput(input);
        var total = 0;
        foreach (var box in parsed)
        {
            var sides = new List<int>
            {
                box.Length * box.Width,
                box.Width * box.Height,
                box.Height * box.Length,
            };

            total += (sides.Sum() * 2) + sides.Min();
        }

        return total;
    }

    public object? PartTwo(string input)
    {
        var parsed = ParseInput(input);
        var total = 0;
        foreach (var box in parsed)
        {
            var measurements = new List<int>
            {
                box.Length,
                box.Width,
                box.Height,
            };
            measurements.Sort();

            total += (measurements.Take(2).Sum() * 2) + (box.Length * box.Width * box.Height);
        }

        return total;
    }

    private static IEnumerable<Dimension> ParseInput(string input)
        => input
            .Lines()
            .Select(static line => line.Split('x').Select(int.Parse))
            .Select(static line =>
            {
                var array = line.ToArray();
                return new Dimension(array[0], array[1], array[2]);
            });

    private record Dimension(int Length, int Width, int Height);
}
