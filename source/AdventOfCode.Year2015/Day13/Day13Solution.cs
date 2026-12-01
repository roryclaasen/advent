// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015;

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2015, 13, "Knights of the Dinner Table")]
public sealed partial class Day13Solution : IProblemSolver
{
    public object? PartOne(string input)
        => GetOptimalHappiness([.. ParseInput(input)]);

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
        var guests = guestArrangements.Select(static x => x.Guest).Distinct().ToArray();
        var happiness = guestArrangements.ToDictionary(static x => (x.Guest, x.Neighbor), static x => x.Happiness);
        var pairHappiness = happiness.ToDictionary(
            static x => x.Key,
            x => x.Value + happiness[(x.Key.Neighbor, x.Key.Guest)]);

        // Rotating the table does not change its score, so keep one guest's seat fixed.
        var permutations = guests.EnumeratePermutations(start: guests[0]);
        var totalHappiness = permutations
            .Select(x => GetTotalHappiness(x, pairHappiness));

        return totalHappiness.Max();
    }

    private static int GetTotalHappiness(List<string> guests, Dictionary<(string Guest, string Neighbor), int> pairHappiness)
    {
        var totalHappiness = 0;
        var totalGuests = guests.Count;
        for (var i = 0; i < totalGuests; i++)
        {
            var guest = guests[i];
            var neighbor = guests[i + 1 == totalGuests ? 0 : i + 1];
            totalHappiness += pairHappiness[(guest, neighbor)];
        }

        return totalHappiness;
    }

    private static IEnumerable<GuestArrangement> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            var match = GuestArrangementRegex().Match(line);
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

    [GeneratedRegex("(?<Guest>\\w+) would (?<gain>lose|gain) (?<happiness>\\d+) happiness units by sitting next to (?<Neighbor>\\w+)\\.")]
    private static partial Regex GuestArrangementRegex();

    private record GuestArrangement(string Guest, string Neighbor, int Happiness);
}
