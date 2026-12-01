// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2016;

using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2016, 6, "Signals and Noise")]
public sealed partial class Day6Solution : IProblemSolver
{
    public int CharacterCount { get; set; } = 8;

    public object? PartOne(string input)
    {
        var charDict = new Dictionary<char, int>[this.CharacterCount];
        foreach (var line in input.Lines())
        {
            foreach (var (i, c) in line.Index())
            {
                if (charDict[i] is null)
                {
                    charDict[i] = [];
                }

                if (charDict[i].TryGetValue(c, out int value))
                {
                    charDict[i][c] = ++value;
                }
                else
                {
                    charDict[i].Add(c, 1);
                }
            }
        }

        var message = new char[this.CharacterCount];
        for (var i = 0; i < this.CharacterCount; i++)
        {
            message[i] = charDict[i].MaxBy(static x => x.Value).Key;
        }

        return new string(message);
    }

    public object? PartTwo(string input)
    {
        var charDict = new Dictionary<char, int>[this.CharacterCount];
        foreach (var line in input.Lines())
        {
            foreach (var (i, c) in line.Index())
            {
                if (charDict[i] is null)
                {
                    charDict[i] = [];
                }

                if (charDict[i].TryGetValue(c, out int value))
                {
                    charDict[i][c] = ++value;
                }
                else
                {
                    charDict[i].Add(c, 1);
                }
            }
        }

        var message = new char[this.CharacterCount];
        for (var i = 0; i < this.CharacterCount; i++)
        {
            message[i] = charDict[i].MinBy(static x => x.Value).Key;
        }

        return new string(message);
    }
}
