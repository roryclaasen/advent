// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2022;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2022, 9, "Rope Bridge")]
public sealed partial class Day9Solution : IProblemSolver
{
    public object? PartOne(string input) => GetTailMovements(2, ParseInput(input));

    public object? PartTwo(string input) => GetTailMovements(10, ParseInput(input));

    private static IEnumerable<Instruction> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            var parts = line.Split(' ');
            yield return new Instruction((Direction)parts[0].ToCharArray()[0], int.Parse(parts[1]));
        }
    }

    private static int GetTailMovements(int numberOfKnots, IEnumerable<Instruction> instructions)
    {
        IntVector2[] knots = new IntVector2[numberOfKnots];

        var tailPositions = new List<IntVector2> { IntVector2.Zero };
        foreach (var (direction, steps) in instructions)
        {
            for (var i = 0; i < steps; i++)
            {
                switch (direction)
                {
                    case Direction.Up:
                        knots[0] += IntVector2.UnitY;
                        break;
                    case Direction.Down:
                        knots[0] -= IntVector2.UnitY;
                        break;
                    case Direction.Left:
                        knots[0] -= IntVector2.UnitX;
                        break;
                    case Direction.Right:
                        knots[0] += IntVector2.UnitX;
                        break;
                    default:
                        throw new FormatException("Unknown direction");
                }

                for (var k = 1; k < knots.Length; k++)
                {
                    var head = knots[k - 1];
                    var tail = knots[k];

                    if (Math.Abs((long)head.X - tail.X) <= 1 && Math.Abs((long)head.Y - tail.Y) <= 1)
                    {
                        continue;
                    }

                    knots[k] = MoveKnot(head, tail);
                }

                tailPositions.Add(knots.Last());
            }
        }

        return tailPositions.Distinct().Count();
    }

    private static IntVector2 MoveKnot(IntVector2 head, IntVector2 tail)
    {
        if (head.X != tail.X)
        {
            if (head.X > tail.X)
            {
                tail += IntVector2.UnitX;
            }
            else
            {
                tail -= IntVector2.UnitX;
            }
        }

        if (head.Y != tail.Y)
        {
            if (head.Y > tail.Y)
            {
                tail += IntVector2.UnitY;
            }
            else
            {
                tail -= IntVector2.UnitY;
            }
        }

        return tail;
    }

    private record Instruction(Direction Direction, int Steps);
}
