// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2024;

using System;
using System.Linq;
using System.Text.RegularExpressions;
using AdventOfCode.Problem;

[Problem(2024, 3, "Mull It Over")]
public sealed partial class Day3Solution : IProblemSolver
{
    [GeneratedRegex(@"do\(\)|don't\(\)|mul\((\d+),(\d+)\)")]
    private static partial Regex SequenceRegex { get; }

    public object? PartOne(string input)
        => SequenceRegex
            .Matches(input)
            .Where(static m => m.Groups[0].Value.StartsWith("mul", StringComparison.Ordinal))
            .Select(static m => (int.Parse(m.Groups[1].ValueSpan), int.Parse(m.Groups[2].ValueSpan)))
            .Sum(static m => m.Item1 * m.Item2);

    public object? PartTwo(string input)
    {
        var enabled = true;
        var total = 0;
        foreach (var match in SequenceRegex.Matches(input).Select(static s => s))
        {
            if (match.Groups[0].Value.Equals("do()", StringComparison.Ordinal))
            {
                enabled = true;
            }
            else if (match.Groups[0].Value.Equals("don't()", StringComparison.Ordinal))
            {
                enabled = false;
            }
            else if (enabled)
            {
                total += int.Parse(match.Groups[1].ValueSpan) * int.Parse(match.Groups[2].ValueSpan);
            }
        }

        return total;
    }
}
