// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2015, 9, "All in a Single Night")]
public sealed partial class Day9Solution : IProblemSolver
{
    [GeneratedRegex("^(?<From>\\w+) to (?<To>\\w+) = (?<Distance>\\d+)$")]
    private static partial Regex InputLineRegex { get; }

    public object? PartOne(string input)
    {
        var roads = ParseInput(input).ToList();
        return TravellingSalesmanByRoadDistance.SolveShortestDistance(roads);
    }

    public object? PartTwo(string input)
    {
        var roads = ParseInput(input).ToList();
        return TravellingSalesmanByRoadDistance.SolveLongestDistance(roads);
    }

    private static IEnumerable<Road<string>> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            var match = InputLineRegex.Match(line);
            if (!match.Success)
            {
                throw new ValidationException($"Input line '{line}' did not match expected format.");
            }

            var from = match.Groups["From"].Value;
            var to = match.Groups["To"].Value;
            var distance = int.Parse(match.Groups["Distance"].Value);
            yield return new Road<string>(from, to, distance);
            yield return new Road<string>(to, from, distance);
        }
    }
}
