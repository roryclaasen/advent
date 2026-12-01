// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using System;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2026, 1, "Dusty Shed")]
public sealed partial class Day1Solution : IProblemSolver
{
    public object? PartOne(string input) => input.Lines()
        .GroupBy(value => value)
        .OrderByDescending(group => group.Count())
        .Take(3)
        .Select(group => group.Key)
        .Select(int.Parse)
        .Product();

    public object? PartTwo(string input) => input.Lines()
        .GroupBy(value => value)
        .OrderBy(group => group.Count())
        .Take(3)
        .Select(group => group.Key)
        .Select(int.Parse)
        .Product();
}
