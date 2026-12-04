// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using System;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2026, 4, "Perilous Pier")]
public sealed partial class Day4Solution : IProblemSolver
{
    public object? PartOne(string input) => input.Lines().Sum(static s => GetFewestRequiredInstructions(s));

    public object? PartTwo(string input) => GetFewestRequiredInstructions(input.ReplaceLineEndings(string.Empty));

    private static int GetFewestRequiredInstructions(ReadOnlySpan<char> barcode)
    {
        for (var period = 1; period < barcode.Length; period++)
        {
            var matches = true;
            for (var offset = 0; offset < period && matches; offset++)
            {
                var known = '?';
                for (var index = offset; index < barcode.Length; index += period)
                {
                    var value = barcode[index];
                    if (value == '?')
                    {
                        continue;
                    }

                    if (known != '?' && known != value)
                    {
                        matches = false;
                        break;
                    }

                    known = value;
                }
            }

            if (matches)
            {
                return period;
            }
        }

        return barcode.Length;
    }
}
