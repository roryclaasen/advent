// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2017;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2017, 7, "Recursive Circus")]
public sealed partial class Day7Solution : IProblemSolver
{
    public object? PartOne(string input) => FindBottom(ParseInput(input));

    public object? PartTwo(string input)
    {
        var programs = ParseInput(input).ToDictionary(static program => program.Name);
        var bottom = FindBottom(programs.Values);
        var totalWeights = new Dictionary<string, int>();
        CalculateTotalWeight(bottom);

        var current = bottom;
        int? expectedWeight = null;
        while (true)
        {
            var program = programs[current];
            var groups = program.Children.GroupBy(child => totalWeights[child]).ToArray();
            if (groups.Length <= 1)
            {
                if (expectedWeight is not int expected)
                {
                    throw new InvalidOperationException("The tower is already balanced.");
                }

                return program.Weight + expected - totalWeights[current];
            }

            int balancedWeight;
            if (expectedWeight is int expectedTotal)
            {
                var childrenWeight = expectedTotal - program.Weight;
                if (childrenWeight % program.Children.Length != 0)
                {
                    throw new InvalidOperationException("The tower cannot be balanced by changing one program's weight.");
                }

                balancedWeight = childrenWeight / program.Children.Length;
            }
            else
            {
                balancedWeight = groups.Single(static group => group.Count() > 1).Key;
            }

            current = program.Children.Single(child => totalWeights[child] != balancedWeight);
            expectedWeight = balancedWeight;
        }

        int CalculateTotalWeight(string name)
        {
            var program = programs[name];
            var total = program.Weight + program.Children.Sum(CalculateTotalWeight);
            totalWeights.Add(name, total);
            return total;
        }
    }

    private static string FindBottom(IEnumerable<TowerProgram> programs) => programs
        .Select(static program => program.Name)
        .Except(programs.SelectMany(static program => program.Children))
        .Single();

    private static IEnumerable<TowerProgram> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            var parts = line.Split(" -> ");
            var details = parts[0].Spaces();
            var children = parts.Length > 1 ? parts[1].Split(", ") : [];
            yield return new TowerProgram(details[0], int.Parse(details[1].Trim('(', ')')), children);
        }
    }

    private record struct TowerProgram(string Name, int Weight, string[] Children);
}
