// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2022;

using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2022, 4, "Camp Cleanup")]
public sealed partial class Day4Solution : IProblemSolver
{
    public object? PartOne(string input)
        => ParseInput(input).Count(static pair => pair.Elf1.Contains(pair.Elf2) || pair.Elf2.Contains(pair.Elf1));

    public object? PartTwo(string input)
        => ParseInput(input).Count(static pair => pair.Elf1.Intersects(pair.Elf2));

    private static IEnumerable<ElfPair> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            var parts = line
                .Split(',')
                .Select(static s => s
                    .Split('-')
                    .Select(int.Parse)
                    .ToArray())
                .Select(static s => new SimpleRange<int>(s[0], s[1]))
                .ToArray();

            yield return new ElfPair(parts[0], parts[1]);
        }
    }

    private record ElfPair(SimpleRange<int> Elf1, SimpleRange<int> Elf2);
}
