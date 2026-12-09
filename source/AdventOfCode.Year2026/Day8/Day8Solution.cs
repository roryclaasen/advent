// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using System;
using AdventOfCode.Problem;
using AdventOfCode.Shared;
using LinkDotNet.StringBuilder;

[Problem(2026, 8, "Word Pass")]
public sealed partial class Day8Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var data = PasswordData.Parse(input);
        var startIndex = data.Start - 1;
        var endIndex = startIndex + data.Length;

        using var sb = new ValueStringBuilder(data.Seed);
        for (var i = 1; sb.Length < endIndex; i++)
        {
            for (var p = (2 * i) - 2; p >= i - 1; p--)
            {
                sb.Append(sb[p]);
            }
        }

        return sb.AsSpan()[startIndex..endIndex].ToString();
    }

    public object? PartTwo(string input)
    {
        var data = PasswordData.Parse(input);
        var startIndex = 100000000000000 + data.Start - 1;

        var password = new Span<char>(new char[data.Length]);
        for (var i = 0; i < data.Length; i++)
        {
            password[i] = data.GetCharacter(startIndex + i);
        }

        return password.ToString();
    }

    private readonly ref struct PasswordData(ReadOnlySpan<char> Seed, int Start, int Length)
    {
        public ReadOnlySpan<char> Seed { get; } = Seed;
        public int Start { get; } = Start;
        public int Length { get; } = Length;

        public static PasswordData Parse(ReadOnlySpan<char> input)
        {
            using var enumerator = input.EnumerateLines();

            // "seed: "
            enumerator.MoveNext();
            var seed = enumerator.Current[6..];

            // "Password start: "
            enumerator.MoveNext();
            var start = enumerator.Current[15..].AsNumber<int>();

            // "Password length: "
            enumerator.MoveNext();
            var length = enumerator.Current[16..].AsNumber<int>();
            return new PasswordData(seed, start, length);
        }

        public char GetCharacter(long position)
        {
            while (position >= this.Seed.Length)
            {
                var relativePosition = position - this.Seed.Length;
                long low = 1;
                var high = position;

                while (low < high)
                {
                    var middle = low + ((high - low) / 2);
                    var appendedLength = (Int128)middle * (middle + 1) / 2;

                    if (appendedLength > relativePosition)
                    {
                        high = middle;
                    }
                    else
                    {
                        low = middle + 1;
                    }
                }

                var step = low;
                var previousLength = (long)(this.Seed.Length + ((Int128)step * (step - 1) / 2));

                var offsetInBlock = position - previousLength;
                position = (2 * step) - 2 - offsetInBlock;
            }

            return this.Seed[(int)position];
        }
    }
}
