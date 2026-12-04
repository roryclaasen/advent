// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2015, 13, "Knights of the Dinner Table")]
public sealed partial class Day13Solution : IProblemSolver
{
    [GeneratedRegex("(?<Guest>\\w+) would (?<gain>lose|gain) (?<happiness>\\d+) happiness units by sitting next to (?<Neighbor>\\w+)\\.")]
    private static partial Regex GuestArrangementRegex { get; }

    public object? PartOne(string input) => GetOptimalHappiness([.. ParseInput(input)]);

    public object? PartTwo(string input)
    {
        var guestArrangements = ParseInput(input).ToList();
        var guests = guestArrangements.Select(static x => x.Guest).Distinct().ToList();
        foreach (var guest in guests)
        {
            guestArrangements.Add(new GuestArrangement("Me", guest, 0));
            guestArrangements.Add(new GuestArrangement(guest, "Me", 0));
        }

        return GetOptimalHappiness(guestArrangements);
    }

    private static int GetOptimalHappiness(List<GuestArrangement> guestArrangements)
    {
        if (guestArrangements.Count == 0)
        {
            throw new InvalidOperationException("No guest arrangements found.");
        }

        var happiness = guestArrangements.ToDictionary(static x => (x.Guest, x.Neighbor), static x => x.Happiness);
        var roads = happiness.Select(x => new Road<string>(
            x.Key.Guest,
            x.Key.Neighbor,
            x.Value + happiness[(x.Key.Neighbor, x.Key.Guest)]))
            .ToArray();

        return (int)TravellingSalesmanCycleByRoadDistance.SolveLongestDistance(roads);
    }

    private static IEnumerable<GuestArrangement> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            var match = GuestArrangementRegex.Match(line);
            if (match.Success)
            {
                var guest = match.Groups["Guest"].Value;
                var neighbor = match.Groups["Neighbor"].Value;
                var happiness = int.Parse(match.Groups["happiness"].Value);
                if (match.Groups["gain"].Value == "lose")
                {
                    happiness *= -1;
                }

                yield return new GuestArrangement(guest, neighbor, happiness);
            }
        }
    }

    private record GuestArrangement(string Guest, string Neighbor, int Happiness);
}
