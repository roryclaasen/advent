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
        var position = IntVector2.Zero;
        var direction = Direction.Up;

        foreach (var instruction in instructions)
        {
            direction = instruction.Direction switch
            {
                'L' => direction.Rotate(-1),
                'R' => direction.Rotate(),
                _ => throw new FormatException("Invalid direction")
            };

            var step = direction.ToIntVector().Multiply(1, -1);
            position += step * instruction.Distance;
        }

        return Math.Abs(position.X) + Math.Abs(position.Y);
    }

    public object? PartTwo(string input)
    {
        var instructions = ParseInput(input);
        var position = IntVector2.Zero;
        var direction = Direction.Up;

        var visited = new HashSet<IntVector2> { position };

        foreach (var instruction in instructions)
        {
            direction = instruction.Direction switch
            {
                'L' => direction.Rotate(-1),
                'R' => direction.Rotate(),
                _ => throw new FormatException("Invalid direction")
            };

            var step = direction.ToIntVector().Multiply(1, -1);
            for (var i = 0; i < instruction.Distance; i++)
            {
                position += step;

                if (visited.Contains(position))
                {
                    return Math.Abs(position.X) + Math.Abs(position.Y);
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
