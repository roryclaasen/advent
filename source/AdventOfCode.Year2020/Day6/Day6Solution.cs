// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2020;

using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2020, 6, "Custom Customs")]
public sealed partial class Day6Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var groups = input.Lines(2).Select(static x => string.Concat(x.Lines()));
        var answers = groups.Select(static x => x.Distinct().Count());
        return answers.Sum();
    }

    public object? PartTwo(string input)
    {
        var groups = input.Lines(2).Select(x => x.Lines());
        var answers = groups.Select(x => x.SelectMany(y => y).GroupBy(y => y).Count(y => y.Count() == x.Length));
        return answers.Sum();
    }
}
