// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015;

using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2015, 17, "No Such Thing as Too Much")]
public sealed partial class Day17Solution : IProblemSolver
{
    public int MaxLiters { get; set; } = 150;

    public object? PartOne(string input)
    {
        var containers = input.Lines().Select(int.Parse).ToArray();

        var combinations = FindAllCombinations(containers, this.MaxLiters);

        return combinations.Count();
    }

    public object? PartTwo(string input)
    {
        var containers = input.Lines().Select(int.Parse).ToArray();

        var combinations = FindAllCombinations(containers, this.MaxLiters);

        return combinations.FirstOrDefault()?.Length;
    }

    private static IEnumerable<int[]> FindAllCombinations(int[] numbers, int target)
        => Enumerable.Range(1, numbers.Length)
            .SelectMany(numbers.Combinations)
            .Where(combination => combination.Sum() == target);
}
