// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2020;

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2020, 2, "Password Philosophy")]
public sealed partial class Day2Solution : IProblemSolver
{
    [GeneratedRegex("(?<Min>\\d+)-(?<Max>\\d+) (?<Character>\\w): (?<Password>\\w+)")]
    private static partial Regex PasswordPolicyRegex { get; }

    public object? PartOne(string input)
    {
        var policies = ParseInput(input);
        return policies.Count(p => p.Password.Count(c => c == p.Character) >= p.Min && p.Password.Count(c => c == p.Character) <= p.Max);
    }

    public object? PartTwo(string input)
    {
        var policies = ParseInput(input);
        return policies.Count(static p => p.Password[p.Min - 1] == p.Character ^ p.Password[p.Max - 1] == p.Character);
    }

    private static IEnumerable<PasswordPolicy> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            var match = PasswordPolicyRegex.Match(line);
            if (match.Success)
            {
                var min = int.Parse(match.Groups["Min"].Value);
                var max = int.Parse(match.Groups["Max"].Value);
                var character = match.Groups["Character"].Value[0];
                var password = match.Groups["Password"].Value;

                yield return new PasswordPolicy(min, max, character, password);
            }
        }
    }

    private record PasswordPolicy(int Min, int Max, char Character, string Password);
}
