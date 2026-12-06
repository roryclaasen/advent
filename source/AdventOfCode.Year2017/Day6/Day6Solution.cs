// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2017;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2017, 6, "Memory Reallocation")]
public sealed partial class Day6Solution : IProblemSolver
{
    public object? PartOne(string input) => FindLoop(input).Cycles;

    public object? PartTwo(string input) => FindLoop(input).LoopSize;

    private static (int Cycles, int LoopSize) FindLoop(string input)
    {
        var banks = input.Tabs().Select(int.Parse).ToArray();
        var seen = new Dictionary<string, int>();
        var cycles = 0;
        while (true)
        {
            var state = string.Join(',', banks);
            if (seen.TryGetValue(state, out var firstSeen))
            {
                return (cycles, cycles - firstSeen);
            }

            seen.Add(state, cycles);

            var selected = Array.IndexOf(banks, banks.Max());
            var blocks = banks[selected];
            banks[selected] = 0;

            var perBank = blocks / banks.Length;
            var remainder = blocks % banks.Length;
            for (var i = 0; i < banks.Length; i++)
            {
                banks[(selected + 1 + i) % banks.Length] += perBank + (i < remainder ? 1 : 0);
            }

            cycles++;
        }
    }
}
