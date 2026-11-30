// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2019;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2019, 3, "Crossed Wires")]
public partial class Day3Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var wires = ParseInput(input);

        var wire1Path = GetPath(wires[0]);
        var wire2Path = GetPath(wires[1]);
        return wire1Path
            .Intersect(wire2Path, new Vector3ComparerAsVector2())
            .Select(static s => Math.Abs(s.X) + Math.Abs(s.Y))
            .Min();
    }

    public object? PartTwo(string input)
    {
        var wires = ParseInput(input);

        var wire1Steps = GetFirstSteps(wires[0]);
        var wire2Steps = GetFirstSteps(wires[1]);
        return wire1Steps.Keys
            .Intersect(wire2Steps.Keys)
            .Select(point => wire1Steps[point] + wire2Steps[point])
            .Min();
    }

    private static Dictionary<Vector2, float> GetFirstSteps(IEnumerable<Instruction> instructions)
    {
        var steps = new Dictionary<Vector2, float>();
        foreach (var point in GetPath(instructions))
        {
            steps.TryAdd(new Vector2(point.X, point.Y), point.Z);
        }

        return steps;
    }

    private static IEnumerable<Vector3> GetPath(IEnumerable<Instruction> instructions)
    {
        var current = Vector3.Zero;

        foreach (var instruction in instructions)
        {
            for (var i = 0; i < instruction.Distance; i++)
            {
                current = instruction.Direction switch
                {
                    Direction.Up => new Vector3(current.X, current.Y + 1, current.Z + 1),
                    Direction.Right => new Vector3(current.X + 1, current.Y, current.Z + 1),
                    Direction.Down => new Vector3(current.X, current.Y - 1, current.Z + 1),
                    Direction.Left => new Vector3(current.X - 1, current.Y, current.Z + 1),
                    _ => throw new InvalidOperationException()
                };

                yield return current;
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

    private class Vector3ComparerAsVector2 : IEqualityComparer<Vector3>
    {
        public bool Equals(Vector3 a, Vector3 b) => a.X == b.X && a.Y == b.Y;

        public int GetHashCode(Vector3 obj) => HashCode.Combine(obj.X, obj.Y);
    }
}
