// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2024;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2024, 8, "Resonant Collinearity")]
public sealed partial class Day8Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var (antentas, width, height) = ParseInput(input);

        var antinodes = new HashSet<IntVector2>();
        void AddAntinode(IntVector2 a, IntVector2 b)
        {
            var c = GetAntinode(a, b);
            if (c.WithinBounds(width, height))
            {
                antinodes.Add(c);
            }
        }

        foreach (var (a, b) in antentas.Select(a => a.Combinations(2)).SelectMany(s => s))
        {
            AddAntinode(a, b);
            AddAntinode(b, a);
        }

        return antinodes.Count;
    }

    public object? PartTwo(string input)
    {
        var (antennas, width, height) = ParseInput(input);

        var antinodes = new HashSet<IntVector2>();
        void AddAntinodes(IntVector2 a, IntVector2 b)
        {
            do
            {
                antinodes.Add(b);
                var c = GetAntinode(a, b);
                b = a;
                a = c;
            } while (b.WithinBounds(width, height));
        }

        foreach (var (a, b) in antennas.Select(a => a.Combinations(2)).SelectMany(s => s))
        {
            AddAntinodes(a, b);
            AddAntinodes(b, a);
        }

        return antinodes.Count;
    }

    private static IntVector2 GetAntinode(IntVector2 a, IntVector2 b) => (2 * a) - b;

    private static InputData ParseInput(string input)
    {
        static IEnumerable<(char Frequency, IntVector2 Position)> GetAntennas(IEnumerable<string> lines)
        {
            foreach (var (y, line) in lines.Index())
            {
                foreach (var (x, c) in line.Index())
                {
                    if (c == '.')
                    {
                        continue;
                    }

                    yield return (c, new IntVector2(x, y));
                }
            }
        }

        var lines = input.Lines();
        return new InputData(GetAntennas(lines).ToLookup(static a => a.Frequency, static a => a.Position), lines[0].Length, lines.Length);
    }

    private record struct InputData(ILookup<char, IntVector2> Antennas, int Width, int Height);
}
