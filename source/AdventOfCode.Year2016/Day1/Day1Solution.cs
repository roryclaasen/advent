// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2016;

using System;
using System.Collections.Generic;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2016, 1, "No Time for a Taxicab")]
public sealed partial class Day1Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var instructions = ParseInput(input);
        var position = (x: 0, y: 0);
        var direction = Direction.Up;

        foreach (var instruction in instructions)
        {
            direction = instruction.Direction switch
            {
                'L' => direction.Rotate(-1),
                'R' => direction.Rotate(),
                _ => throw new FormatException("Invalid direction")
            };

            position = direction switch
            {
                Direction.Up => (position.x, position.y + instruction.Distance),
                Direction.Right => (position.x + instruction.Distance, position.y),
                Direction.Down => (position.x, position.y - instruction.Distance),
                Direction.Left => (position.x - instruction.Distance, position.y),
                _ => throw new InvalidOperationException("Invalid direction")
            };
        }

        return Math.Abs(position.x) + Math.Abs(position.y);
    }

    public object? PartTwo(string input)
    {
        var instructions = ParseInput(input);
        var position = (x: 0, y: 0);
        var direction = Direction.Up;

        var visited = new HashSet<(int X, int Y)> { position };

        foreach (var instruction in instructions)
        {
            direction = instruction.Direction switch
            {
                'L' => direction.Rotate(-1),
                'R' => direction.Rotate(),
                _ => throw new FormatException("Invalid direction")
            };

            for (var i = 0; i < instruction.Distance; i++)
            {
                position = direction switch
                {
                    Direction.Up => (position.x, position.y + 1),
                    Direction.Right => (position.x + 1, position.y),
                    Direction.Down => (position.x, position.y - 1),
                    Direction.Left => (position.x - 1, position.y),
                    _ => throw new InvalidOperationException("Invalid direction")
                };

                if (visited.Contains(position))
                {
                    return Math.Abs(position.x) + Math.Abs(position.y);
                }

                visited.Add(position);
            }
        }

        throw new InvalidOperationException("No location visited twice");
    }

    private static IEnumerable<Instruction> ParseInput(string input)
    {
        foreach (var instruction in input.Split(", "))
        {
            yield return new Instruction(instruction[0], int.Parse(instruction[1..]));
        }
    }

    private record Instruction(char Direction, int Distance);
}
