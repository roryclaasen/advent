// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2017;

using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2017, 2, "Corruption Checksum")]
public sealed partial class Day2Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var sum = 0;
        foreach (var row in ParseInput(input))
        {
            sum += row.Max() - row.Min();
        }

        return sum;
    }

    public object? PartTwo(string input)
    {
        var sum = 0;
        foreach (var row in ParseInput(input))
        {
            foreach (var (a, b) in row.Combinations(2))
            {
                if (a % b == 0)
                {
                    sum += a / b;
                }

                if (b % a == 0)
                {
                    sum += b / a;
                }
            }
        }

        return sum;
    }

    private static IEnumerable<int[]> ParseInput(string input)
    {
        foreach (var line in input.Replace('\t', ' ').Lines())
        {
            yield return line.Split(' ').Select(int.Parse).ToArray();
        }
    }
}
