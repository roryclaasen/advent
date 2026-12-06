// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2017;

using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2017, 5, "A Maze of Twisty Trampolines, All Alike")]
public sealed partial class Day5Solution : IProblemSolver
{
    public object? PartOne(string input) => CountSteps(input, decreaseLargeOffsets: false);

    public object? PartTwo(string input) => CountSteps(input, decreaseLargeOffsets: true);

    private static int CountSteps(string input, bool decreaseLargeOffsets)
    {
        var offsets = input.Lines().Select(int.Parse).ToArray();
        var position = 0;
        var steps = 0;
        while (position >= 0 && position < offsets.Length)
        {
            var offset = offsets[position];
            offsets[position] += decreaseLargeOffsets && offset >= 3 ? -1 : 1;
            position += offset;
            steps++;
        }

        return steps;
    }
}
