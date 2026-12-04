// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2015, 24, "It Hangs in the Balance")]
public sealed partial class Day24Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var packages = ParseInput(input).ToArray();
        return FindBestQE(packages, 3);
    }

    public object? PartTwo(string input)
    {
        var packages = ParseInput(input).ToArray();
        return FindBestQE(packages, 4);
    }

    private static long FindBestQE(int[] packages, int groups)
    {
        var targetWeight = packages.Sum() / groups;

        for (var count = 1; count <= packages.Length; count++)
        {
            var best = packages.Combinations(count)
                .Where(combination => combination.Sum() == targetWeight)
                .Min(static combination => (long?)combination.Product<int, long>());
            if (best.HasValue)
            {
                return best.Value;
            }
        }

        throw new InvalidOperationException("No solution found");
    }

    private static IEnumerable<int> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            yield return int.Parse(line);
        }
    }
}
