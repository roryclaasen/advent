// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2019;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2019, 3, "Crossed Wires")]
public sealed partial class Day3Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var wires = ParseInput(input);

        var wire1Path = GetPath(wires[0]);
        var wire2Path = GetPath(wires[1]);
        return wire1Path
            .Select(static point => point.Position)
            .Intersect(wire2Path.Select(static point => point.Position))
            .Min(static s => Math.Abs(s.X) + Math.Abs(s.Y));
    }

    public object? PartTwo(string input)
    {
        var wires = ParseInput(input);

        var wire1Steps = GetFirstSteps(wires[0]);
        var wire2Steps = GetFirstSteps(wires[1]);
        return wire1Steps.Keys
            .Intersect(wire2Steps.Keys)
            .Min(point => wire1Steps[point] + wire2Steps[point]);
    }

    private static Dictionary<IntVector2, int> GetFirstSteps(IEnumerable<Instruction> instructions)
    {
        var steps = new Dictionary<IntVector2, int>();
        foreach (var (position, stepCount) in GetPath(instructions))
        {
            steps.TryAdd(position, stepCount);
        }

        return steps;
    }

    private static IEnumerable<(IntVector2 Position, int Steps)> GetPath(IEnumerable<Instruction> instructions)
    {
        var current = IntVector2.Zero;
        var steps = 0;

        foreach (var instruction in instructions)
        {
            var offset = instruction.Direction.ToIntVector();
            var step = new IntVector2(offset.X, -offset.Y);
            for (var i = 0; i < instruction.Distance; i++)
            {
                current += step;
                steps++;

                yield return (current, steps);
            }
        }
    }

    private static IEnumerable<Instruction>[] ParseInput(string input)
    {
        static IEnumerable<Instruction> ParseLine(string line) => line
            .Split(',')
            .Select(static ins => new Instruction((Direction)ins[0], int.Parse(ins[1..])));

        return [.. input.Lines().Select(ParseLine)];
    }

    private record Instruction(Direction Direction, int Distance);
}
