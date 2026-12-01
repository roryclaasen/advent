// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2022;

using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2022, 1, "Calorie Counting")]
public sealed partial class Day1Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var elves = ParseInput(input);
        var max = elves.MaxBy(static e => e.Calories);
        return max?.Calories;
    }

    public object? PartTwo(string input)
    {
        var elves = ParseInput(input);
        return elves
            .Select(static e => e.Calories)
            .Order()
            .TakeLast(3)
            .Sum();
    }

    private static IEnumerable<Elf> ParseInput(string input)
    {
        foreach (var section in input.Lines(2))
        {
            yield return new Elf(section.Lines().Sum(int.Parse));
        }
    }

    private record Elf(int Calories);
}
