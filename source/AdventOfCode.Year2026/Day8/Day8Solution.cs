// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AdventOfCode.Problem;
using AdventOfCode.Shared;
using LinkDotNet.StringBuilder;

[Problem(2026, 8, "Word Pass")]
public sealed partial class Day8Solution : IProblemSolver
{
    public object? PartOne(string input) => Solve(input);

    public object? PartTwo(string input) => Solve(input, 100000000000000);

    private static string Solve(ReadOnlySpan<char> input, long startOffset = 0)
    {
        var data = InputData.Parse(input);
        var startIndex = startOffset + data.Start - 1;
        var endIndex = startIndex + data.Length;

        using var sb = new ValueStringBuilder(data.Seed);
        sb.EnsureCapacity(endIndex);

        for (var i = 1; sb.Length < endIndex; i++)
        {
            for (var p = (2 * i) - 2; p >= i - 1; p--)
            {
                sb.Append(sb[p]);
            }
        }

        return sb.AsSpan()[startIndex..endIndex].ToString();
    }

    private readonly ref struct InputData(ReadOnlySpan<char> Seed, int Start, int Length)
    {
        public ReadOnlySpan<char> Seed { get; } = Seed;
        public int Start { get; } = Start;
        public int Length { get; } = Length;

        public static InputData Parse(ReadOnlySpan<char> input)
        {
            var enumerator = input.EnumerateLines();

            // "seed: "
            enumerator.MoveNext();
            var seed = enumerator.Current[6..];

            // "Password start: "
            enumerator.MoveNext();
            var start = int.Parse(enumerator.Current[15..]);

            // "Password length: "
            enumerator.MoveNext();
            var length = int.Parse(enumerator.Current[16..]);
            return new InputData(seed, start, length);
        }
    }
}
