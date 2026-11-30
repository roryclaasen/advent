// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Linq;

public static class TravellingSalesmanByRoadDistance
{
    public static List<Road<T>> CityRouteToRoadRoute<T>(List<T> route, List<Road<T>> roads) where T : class
    {
        ArgumentNullException.ThrowIfNull(route, nameof(route));
        ArgumentNullException.ThrowIfNull(roads, nameof(roads));

        var lookup = CreateRoadLookup(roads);
        var result = new List<Road<T>>(Math.Max(0, route.Count - 1));
        for (int i = 0; i < route.Count - 1; i++)
        {
            result.Add(GetRoad(lookup, route[i], route[i + 1]));
        }

        return result;
    }

    public static List<T> SolveLongest<T>(List<Road<T>> roads, T start, T end) where T : class
        => Solve(roads, start, end, longest: true);

    public static List<T> SolveShortest<T>(List<Road<T>> roads, T start, T end) where T : class
        => Solve(roads, start, end, longest: false);

    public record Road<T>(T From, T To, float Distance) where T : class;

    private static List<T> Solve<T>(List<Road<T>> roads, T start, T end, bool longest) where T : class
    {
        ArgumentNullException.ThrowIfNull(roads, nameof(roads));

        var lookup = CreateRoadLookup(roads);
        var cities = roads.SelectMany(static r => new[] { r.From, r.To }).Distinct().ToList();
        List<T>? bestPath = null;
        var bestDistance = 0f;

        foreach (var permutation in cities.EnumeratePermutations(start, end))
        {
            var distance = 0f;
            for (int i = 0; i < permutation.Count - 1; i++)
            {
                distance += GetRoad(lookup, permutation[i], permutation[i + 1]).Distance;
            }

            if (bestPath is null || (longest ? distance > bestDistance : distance < bestDistance))
            {
                bestDistance = distance;
                bestPath = permutation;
            }
        }

        return bestPath ?? throw new InvalidOperationException("No route visits every city with the requested endpoints.");
    }

    private static Dictionary<(T From, T To), Road<T>> CreateRoadLookup<T>(List<Road<T>> roads) where T : class
    {
        var lookup = new Dictionary<(T From, T To), Road<T>>(roads.Count);
        foreach (var road in roads)
        {
            lookup.TryAdd((road.From, road.To), road);
        }

        return lookup;
    }

    private static Road<T> GetRoad<T>(Dictionary<(T From, T To), Road<T>> roads, T from, T to) where T : class
        => roads.TryGetValue((from, to), out var road)
            ? road
            : throw new ArgumentException($"No road found between {from} and {to}", nameof(roads));
}
