// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2017;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2017, 4, "High-Entropy Passphrases")]
public sealed partial class Day4Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var validCount = 0;
        var words = new HashSet<string>();
        foreach (var line in input.Lines())
        {
            words.Clear();
            if (line.Spaces().All(words.Add))
            {
                validCount++;
            }
        }

        return validCount;
    }

    public object? PartTwo(string input)
    {
        var validCount = 0;
        var words = new HashSet<string>();
        foreach (var line in input.Lines())
        {
            words.Clear();
            if (line.Spaces().All(word => words.Add(new string([..word.Order()]))))
            {
                validCount++;
            }
        }

        return validCount;
    }
}
