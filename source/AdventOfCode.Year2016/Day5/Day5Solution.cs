// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2016;

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using AdventOfCode.Problem;
using CommunityToolkit.HighPerformance.Helpers;

[Problem(2016, 5, "How About a Nice Game of Chess?")]
public sealed partial class Day5Solution : IProblemSolver
{
    private const int BatchSize = 65_536;

    private readonly List<(byte Position, byte Value)> matches = [];
    private long nextIndex;

    public object? PartOne(string input) => this.FindPassword(input, usePositions: false);

    public object? PartTwo(string input) => this.FindPassword(input, usePositions: true);

    private string FindPassword(string input, bool usePositions)
    {
        const string hex = "0123456789abcdef";

        Span<char> password = stackalloc char[8];
        password.Clear();
        var found = 0;
        var matchIndex = 0;
        while (found < password.Length)
        {
            for (; matchIndex < this.matches.Count && found < password.Length; matchIndex++)
            {
                var (Position, Value) = this.matches[matchIndex];
                var position = usePositions ? Position : found;
                if (position < password.Length && password[position] == '\0')
                {
                    password[position] = hex[usePositions ? Value : Position];
                    found++;
                }
            }

            if (found < password.Length)
            {
                this.SearchNextBatch(input);
            }
        }

        return new string(password);
    }

    private void SearchNextBatch(string input)
    {
        var workerCount = Environment.ProcessorCount;
        var batchMatches = new List<(byte Position, byte Value)>[workerCount];
        var start = this.nextIndex;
        ParallelHelper.For(0, workerCount, new FindMatchesAction(input, start, batchMatches));

        // Consume ranges in index order, not in the order that workers finish.
        foreach (var matches in batchMatches)
        {
            this.matches.AddRange(matches);
        }

        this.nextIndex += (long)workerCount * BatchSize;
    }

    private readonly struct FindMatchesAction(string input, long start, List<(byte Position, byte Value)>[] matches) : IAction
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Invoke(int worker)
        {
            matches[worker] = FindMatches(input, start + ((long)worker * BatchSize));
        }

        [SuppressMessage("Security", "CA5351:Do Not Use Broken Cryptographic Algorithms", Justification = "MD5 is required by the puzzle and is not used for security.")]
        [SuppressMessage("Performance", "CA1850:Prefer static HashData method over ComputeHash", Justification = "Reusing the MD5 instance is faster for millions of small hashes.")]
        private static List<(byte Position, byte Value)> FindMatches(string input, long start)
        {
            var matches = new List<(byte Position, byte Value)>();
            var inputLength = Encoding.ASCII.GetByteCount(input);
            var buffer = new byte[inputLength + 20];
            Encoding.ASCII.GetBytes(input, buffer);
            Span<byte> hash = stackalloc byte[16];

            using var md5 = MD5.Create();
            var end = start + BatchSize;
            for (var index = start; index < end; index++)
            {
                if (!index.TryFormat(buffer.AsSpan(inputLength), out var digitsWritten))
                {
                    throw new InvalidOperationException("The hash input buffer is too small.");
                }

                if (!md5.TryComputeHash(buffer.AsSpan(0, inputLength + digitsWritten), hash, out _))
                {
                    throw new CryptographicException("The MD5 hash buffer is too small.");
                }

                // Five leading hexadecimal zeroes occupy two bytes and the high nibble of the third.
                if (hash[0] != 0 || hash[1] != 0 || hash[2] >= 16)
                {
                    continue;
                }

                matches.Add((hash[2], (byte)(hash[3] >> 4)));
            }

            return matches;
        }
    }
}
