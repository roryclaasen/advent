// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2020;

using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2020, 7, "Handy Haversacks")]
public sealed partial class Day7Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var bagRules = ParseInput(input).ToList();

        var bags = new HashSet<string>();
        var queue = new Queue<string>();
        queue.Enqueue("shiny gold");

        while (queue.Count > 0)
        {
            var color = queue.Dequeue();
            foreach (var bag in bagRules.Where(b => b.Bags.Any(b => b.Bag == color)))
            {
                if (bags.Add(bag.Color))
                {
                    queue.Enqueue(bag.Color);
                }
            }
        }

        return bags.Count;
    }

    public object? PartTwo(string input)
    {
        var bagRules = ParseInput(input).ToDictionary(static b => b.Color);

        int CountBags(string color)
        {
            var bag = bagRules[color];
            return bag.Bags.Sum(b => b.Count + (b.Count * CountBags(b.Bag)));
        }

        return CountBags("shiny gold");
    }

    private static IEnumerable<Bag> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            var split = line.Split(" bags contain ");
            var color = split[0];
            var bags = split[1]
                .Split(", ")
                .Select(static s => s.Replace(" bags", string.Empty).Replace(" bag", string.Empty).Replace(".", string.Empty))
                .Select(static r => r.Split(" ", 2))
                .Where(static r => r[0] != "no")
                .Select(static r => (int.Parse(r[0]), r[1]))
                .ToList();
            yield return new Bag(color, bags);
        }
    }

    private record class Bag(string Color, List<(int Count, string Bag)> Bags);
}
