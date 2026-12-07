// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015;

using System;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2015, 20, "Infinite Elves and Infinite Houses")]
public sealed partial class Day20Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var target = int.Parse(input) / 10;
        return Array.FindIndex(target.GetFactorSums(), 1, sum => sum >= target);
    }

    public object? PartTwo(string input)
    {
        var target = int.Parse(input) / 11;
        return Array.FindIndex(target.GetFactorSums(50), 1, sum => sum >= target);
    }
}
