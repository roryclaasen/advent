// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2025;

using System;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2025, 1, "Secret Entrance")]
public sealed partial class Day1Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var position = 50;
        var clicks = 0;
        foreach (var line in input.EnumerateLines())
        {
            var (direction, offset) = ParseInstruction(line);
            position = direction switch
            {
                Direction.Left => position - offset,
                Direction.Right => position + offset,
                _ => throw new InvalidOperationException("Invalid direction")
            };

            while (position < 0 || position > 99)
            {
                if (position > 99)
                {
                    position -= 100;
                }
                else if (position < 0)
                {
                    position += 100;
                }
            }

            if (position == 0)
            {
                clicks++;
            }
        }

        return clicks;
    }

    public object? PartTwo(string input)
    {
        var position = 50;
        var clicks = 0;
        foreach (var line in input.EnumerateLines())
        {
            var (direction, offset) = ParseInstruction(line);
            for (var i = 1; i <= offset; i++)
            {
                position = direction switch
                {
                    Direction.Left => position - 1,
                    Direction.Right => position + 1,
                    _ => throw new InvalidOperationException("Invalid direction")
                };

                if (position > 99)
                {
                    position = 0;
                }
                else if (position < 0)
                {
                    position = 99;
                }

                if (position == 0)
                {
                    clicks++;
                }
            }
        }

        return clicks;
    }

    private static (Direction Direction, int Offset) ParseInstruction(ReadOnlySpan<char> line) => ((Direction)line[0], int.Parse(line[1..]));
}
