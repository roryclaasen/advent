// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2026, 5, "Rhythmic Factory")]
public sealed partial class Day5Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        HashSet<long> reachable = [0];
        HashSet<long> frontier = [0];

        var buttons = ParseInput(input);
        for (var presses = 0; presses < 3; presses++)
        {
            HashSet<long> next = [];
            foreach (var value in frontier)
            {
                foreach (var button in buttons)
                {
                    var result = button.Invoke(value);
                    if (reachable.Add(result))
                    {
                        next.Add(result);
                    }
                }
            }

            frontier = next;
        }

        return reachable.Sum();
    }

    public object? PartTwo(string input)
    {
        const long largestValue = 9999;

        HashSet<long> reachable = [0];
        Queue<long> pending = new();
        pending.Enqueue(0);

        var buttons = ParseInput(input);
        while (pending.TryDequeue(out var value))
        {
            foreach (var button in buttons)
            {
                var result = button.Invoke(value);
                if (result <= largestValue && reachable.Add(result))
                {
                    pending.Enqueue(result);
                }
            }
        }

        return reachable.Sum();
    }

    private static Func<long, long>[] ParseInput(string input)
    {
        return [.. input.Split(' ').Select(ParseButtonFunction)];

        static Func<long, long> ParseButtonFunction(string token)
        {
            if (token.Length < 3 || token[0] != '[' || token[^1] != ']')
            {
                throw new FormatException($"Invalid microwave button: {token}");
            }

            var button = token[1..^1];
            if (button == "oct")
            {
                return MathUtils.ToOctalDigits;
            }

            if (button == "bksp")
            {
                return static value => value.SplitDigits(1).Quotient;
            }

            if (button[0] == '*')
            {
                var factor = long.Parse(button.AsSpan(1));
                return value => checked(value * factor);
            }

            if (button[0] == '/')
            {
                var divisor = long.Parse(button.AsSpan(1));
                return value => value / divisor;
            }

            var arrow = button.IndexOf("->", StringComparison.Ordinal);
            if (arrow >= 0)
            {
                var from = button[..arrow];
                var to = button[(arrow + 2)..];
                return value => long.Parse(value.ToString().Replace(from, to, StringComparison.Ordinal));
            }

            var number = long.Parse(button);
            var shift = 1L;
            for (var digit = 0; digit < number.CountDigits(); digit++)
            {
                shift = checked(shift * 10);
            }

            return value => checked((value * shift) + number);
        }
    }
}
