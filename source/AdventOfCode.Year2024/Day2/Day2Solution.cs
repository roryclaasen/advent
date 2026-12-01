// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2024;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2024, 2, "Red-Nosed Reports")]
public sealed partial class Day2Solution : IProblemSolver
{
    public object? PartOne(string input)
        => ParseInput(input).Count(AreLevelsSafe);

    public object? PartTwo(string input)
    {
        static bool PartTwoSafe(List<int> report)
        {
            if (AreLevelsSafe(report))
            {
                return true;
            }

            for (var i = 0; i < report.Count; i++)
            {
                var newReport = new List<int>(report);
                newReport.RemoveAt(i);
                if (AreLevelsSafe(newReport))
                {
                    return true;
                }
            }

            return false;
        }

        return ParseInput(input).Count(PartTwoSafe);
    }

    private static IEnumerable<List<int>> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            yield return line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        }
    }

    private static bool AreLevelsSafe(List<int> report)
    {
        var first = report[0];
        var second = report[1];

        var firstDiff = Math.Abs(first - second);
        if (firstDiff < 1 || firstDiff > 3)
        {
            return false;
        }

        var direction = second.CompareTo(first);

        var last = second;
        for (var i = 2; i < report.Count; i++)
        {
            var level = report[i];
            if (level.CompareTo(last) != direction)
            {
                return false;
            }

            var diff = Math.Abs(level - last);
            if (diff < 1 || diff > 3)
            {
                return false;
            }

            last = level;
        }

        return true;
    }
}
