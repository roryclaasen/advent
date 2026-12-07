// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2026, 7, "Lava Flows")]
public sealed partial class Day7Solution : IProblemSolver
{
    [GeneratedRegex(@"^(?<Label>[A-Z]+) is at (?<X>[+-]?\d+),(?<Y>[+-]?\d+)$")]
    private static partial Regex LocationKnown { get; }

    [GeneratedRegex(@"^(?<Label>[A-Z]+) is (?<X>[+-]\d+),(?<Y>[+-]\d+) from (?<From>[A-Z]+)$")]
    private static partial Regex LocationRelative { get; }

    [GeneratedRegex(@"^(?<Label>[A-Z]+) is between (?<First>[A-Z]+) and (?<Second>[A-Z]+)$")]
    private static partial Regex LocationBetween { get; }

    public object? PartOne(string input)
    {
        var inputData = ParseInput(input);
        var resolving = new HashSet<string>();
        if (!TryResolveLocation("SHOVEL", out var shovel))
        {
            throw new InvalidOperationException("Could not resolve SHOVEL from the available location definitions.");
        }

        return $"{shovel.X},{shovel.Y}";

        bool TryResolveLocation(string label, out (int X, int Y) location)
        {
            if (inputData.KnownLocations.TryGetValue(label, out location))
            {
                return true;
            }

            if (!resolving.Add(label))
            {
                return false;
            }

            try
            {
                foreach (var relative in inputData.RelativeLocations[label])
                {
                    if (TryResolveLocation(relative.From, out var from))
                    {
                        location = (from.X + relative.X, from.Y + relative.Y);
                        inputData.KnownLocations[label] = location;
                        return true;
                    }
                }

                foreach (var between in inputData.BetweenLocations[label])
                {
                    if (TryResolveLocation(between.First, out var first) && TryResolveLocation(between.Second, out var second))
                    {
                        location = ((first.X + second.X) / 2, (first.Y + second.Y) / 2);
                        inputData.KnownLocations[label] = location;
                        return true;
                    }
                }

                return false;
            }
            finally
            {
                resolving.Remove(label);
            }
        }
    }

    public object? PartTwo(string input)
    {
        return null;
    }

    private static InputData ParseInput(string input)
    {
        var knownLocations = new Dictionary<string, (int X, int Y)>();
        var relativeLocations = new List<RelativeLocation>();
        var betweenLocations = new List<BetweenLocation>();

        foreach (var line in input.Lines())
        {
            var locationKnownMatch = LocationKnown.Match(line);
            if (locationKnownMatch.Success)
            {
                var label = locationKnownMatch.Groups["Label"].Value;
                var x = int.Parse(locationKnownMatch.Groups["X"].Value);
                var y = int.Parse(locationKnownMatch.Groups["Y"].Value);
                knownLocations[label] = (x, y);
                continue;
            }

            var locationRelativeMatch = LocationRelative.Match(line);
            if (locationRelativeMatch.Success)
            {
                var label = locationRelativeMatch.Groups["Label"].Value;
                var x = int.Parse(locationRelativeMatch.Groups["X"].Value);
                var y = int.Parse(locationRelativeMatch.Groups["Y"].Value);
                var from = locationRelativeMatch.Groups["From"].Value;
                relativeLocations.Add(new RelativeLocation(label, x, y, from));
                continue;
            }

            var locationBetweenMatch = LocationBetween.Match(line);
            if (locationBetweenMatch.Success)
            {
                var label = locationBetweenMatch.Groups["Label"].Value;
                var first = locationBetweenMatch.Groups["First"].Value;
                var second = locationBetweenMatch.Groups["Second"].Value;
                betweenLocations.Add(new BetweenLocation(label, first, second));
                continue;
            }

            throw new InvalidOperationException($"Could not parse line: {line}");
        }

        return new InputData(knownLocations, relativeLocations.ToLookup(r => r.Label), betweenLocations.ToLookup(b => b.Label));
    }

    private record InputData(
        Dictionary<string, (int X, int Y)> KnownLocations,
        ILookup<string, RelativeLocation> RelativeLocations,
        ILookup<string, BetweenLocation> BetweenLocations);

    private record struct RelativeLocation(string Label, int X, int Y, string From);

    private record struct BetweenLocation(string Label, string First, string Second);
}
