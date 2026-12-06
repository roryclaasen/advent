// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2017;

using System;
using System.Collections.Generic;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2017, 3, "Spiral Memory")]
public sealed partial class Day3Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var inputInt = int.Parse(input);
        var size = Math.Ceiling(Math.Sqrt(inputInt));
        var center = Math.Ceiling((size - 1) / 2);
        var steps = Math.Max(0, center - 1 + Math.Abs(center - (inputInt % size)));
        return steps;
    }

    public object? PartTwo(string input)
    {
        var target = int.Parse(input);
        var position = IntVector2.Zero;
        var direction = Direction.Right;
        var values = new Dictionary<IntVector2, long> { [position] = 1 };
        var value = 1L;

        while (value <= target)
        {
            position += direction.ToIntVector();
            value = 0;
            foreach (var neighbor in position.EightNeighbors())
            {
                value += values.GetValueOrDefault(neighbor);
            }

            values.Add(position, value);

            var nextDirection = direction.Rotate(-1);
            if (!values.ContainsKey(position + nextDirection.ToIntVector()))
            {
                direction = nextDirection;
            }
        }

        return value;
    }
}
