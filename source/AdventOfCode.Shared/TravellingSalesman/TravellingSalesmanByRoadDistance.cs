// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Numerics;

public static class TravellingSalesmanByRoadDistance
{
    public static List<Road<T>> CityRouteToRoadRoute<T>(IReadOnlyList<T> route, IReadOnlyCollection<Road<T>> roads) where T : class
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

    /// <summary>Finds the longest directed route visiting every city once, optionally fixing its endpoints.</summary>
    public static List<T> SolveLongest<T>(IReadOnlyCollection<Road<T>> roads, T? start = null, T? end = null) where T : class
        => CreateRoute(Solve(roads, start, end, longest: true));

    /// <summary>Finds the shortest directed route visiting every city once, optionally fixing its endpoints.</summary>
    public static List<T> SolveShortest<T>(IReadOnlyCollection<Road<T>> roads, T? start = null, T? end = null) where T : class
        => CreateRoute(Solve(roads, start, end, longest: false));

    /// <summary>Returns the longest route's distance without constructing the route.</summary>
    public static float SolveLongestDistance<T>(IReadOnlyCollection<Road<T>> roads, T? start = null, T? end = null) where T : class
        => Solve(roads, start, end, longest: true).Distance;

    /// <summary>Returns the shortest route's distance without constructing the route.</summary>
    public static float SolveShortestDistance<T>(IReadOnlyCollection<Road<T>> roads, T? start = null, T? end = null) where T : class
        => Solve(roads, start, end, longest: false).Distance;

    internal static float SolveCycleDistance<T>(IReadOnlyCollection<Road<T>> roads, bool longest) where T : class
        => Solve(roads, null, null, longest, closedCycle: true).Distance;

    private static (List<T> Cities, BigInteger Order, float Distance) Solve<T>(IReadOnlyCollection<Road<T>> roads, T? start, T? end, bool longest, bool closedCycle = false) where T : class
    {
        ArgumentNullException.ThrowIfNull(roads, nameof(roads));

        var cities = new List<T>();
        var indices = new Dictionary<T, int>();
        foreach (var road in roads)
        {
            AddCity(road.From);
            AddCity(road.To);
        }

        var startIndex = closedCycle && cities.Count > 0 ? 0 : GetEndpointIndex(start, nameof(start));
        var endIndex = GetEndpointIndex(end, nameof(end));
        if (startIndex >= 0 && startIndex == endIndex && cities.Count > 1)
        {
            throw new InvalidOperationException("No route visits every city with the requested endpoints.");
        }

        if (cities.Count == 0)
        {
            return (cities, BigInteger.Zero, 0f);
        }

        var distances = new float?[cities.Count, cities.Count];
        foreach (var road in roads)
        {
            distances[indices[road.From], indices[road.To]] ??= road.Distance;
        }

        if (!CanAccumulateExactly(distances, cities.Count + (closedCycle ? 1 : 0)))
        {
            var searched = Search();
            return (cities, searched.Order, searched.Distance);
        }

        var bits = new BigInteger[cities.Count];
        for (var i = 0; i < bits.Length; i++)
        {
            bits[i] = BigInteger.One << i;
        }

        var allCities = (BigInteger.One << cities.Count) - BigInteger.One;
        var cache = new Dictionary<(BigInteger Visited, int Last), RouteState?>();
        RouteState? best = null;
        for (var last = 0; last < cities.Count; last++)
        {
            if (endIndex >= 0 && last != endIndex)
            {
                continue;
            }

            if (FindBest(allCities, last) is { } candidate)
            {
                candidate = CompleteRoute(candidate, last);
                if (IsBetter(candidate, best, longest))
                {
                    best = candidate;
                }
            }
        }

        return best is { } result
            ? (cities, result.Order, result.Distance)
            : throw new InvalidOperationException("No route visits every city with the requested endpoints.");

        void AddCity(T city)
        {
            if (indices.TryAdd(city, cities.Count))
            {
                cities.Add(city);
            }
        }

        int GetEndpointIndex(T? city, string parameter)
            => city is null
                ? -1
                : indices.TryGetValue(city, out var index)
                    ? index
                    : throw new ArgumentException("The endpoint must be in the input.", parameter);

        RouteState CompleteRoute(RouteState route, int last)
            => closedCycle && cities.Count > 1
                ? route with { Distance = route.Distance + (distances[last, startIndex] ?? throw new ArgumentException($"No road found between {cities[last]} and {cities[startIndex]}", nameof(roads))) }
                : route;

        RouteState? FindBest(BigInteger visited, int last)
        {
            var key = (visited, last);
            if (cache.TryGetValue(key, out var cached))
            {
                return cached;
            }

            RouteState? result = null;
            var remaining = visited ^ bits[last];
            if (remaining.IsZero)
            {
                if (startIndex < 0 || last == startIndex)
                {
                    result = new RouteState(0f, last);
                }
            }
            else if (last != startIndex)
            {
                for (var previous = 0; previous < cities.Count; previous++)
                {
                    if ((remaining & bits[previous]).IsZero || FindBest(remaining, previous) is not { } prefix)
                    {
                        continue;
                    }

                    var distance = distances[previous, last] ?? throw new ArgumentException($"No road found between {cities[previous]} and {cities[last]}", nameof(roads));
                    // Base-N route digits preserve input-order ties without allocating candidate paths.
                    var candidate = new RouteState(prefix.Distance + distance, (prefix.Order * cities.Count) + last);
                    if (IsBetter(candidate, result, longest))
                    {
                        result = candidate;
                    }
                }
            }

            cache.Add(key, result);
            return result;
        }

        RouteState Search()
        {
            var visited = new bool[cities.Count];
            RouteState? bestRoute = null;
            Visit(0, -1, 0f, BigInteger.Zero);
            return bestRoute ?? throw new InvalidOperationException("No route visits every city with the requested endpoints.");

            void Visit(int depth, int previous, float distance, BigInteger order)
            {
                if (depth == cities.Count)
                {
                    var candidate = CompleteRoute(new RouteState(distance, order), previous);
                    if (IsBetter(candidate, bestRoute, longest))
                    {
                        bestRoute = candidate;
                    }

                    return;
                }

                for (var city = 0; city < cities.Count; city++)
                {
                    if (visited[city]
                        || (depth == 0 && startIndex >= 0 && city != startIndex)
                        || (endIndex >= 0 && (depth == cities.Count - 1 ? city != endIndex : city == endIndex)))
                    {
                        continue;
                    }

                    var nextDistance = depth == 0
                        ? 0f
                        : distance + (distances[previous, city] ?? throw new ArgumentException($"No road found between {cities[previous]} and {cities[city]}", nameof(roads)));
                    visited[city] = true;
                    Visit(depth + 1, city, nextDistance, (order * cities.Count) + city);
                    visited[city] = false;
                }
            }
        }
    }

    private static bool CanAccumulateExactly(float?[,] distances, int cityCount)
    {
        var maximum = 0d;
        foreach (var distance in distances)
        {
            if (distance is { } value)
            {
                if (!float.IsFinite(value))
                {
                    return false;
                }

                maximum = Math.Max(maximum, Math.Abs(value));
            }
        }

        var bound = maximum * Math.Max(1, cityCount - 1);
        if (bound > float.MaxValue)
        {
            return false;
        }

        // All partial sums are exact when their common binary unit fits in float's 24-bit significand.
        var scale = bound == 0d ? 1d : Math.ScaleB(1d, 23 - Math.ILogB(bound));
        foreach (var distance in distances)
        {
            if (distance is { } value && value * scale != Math.Truncate(value * scale))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsBetter(RouteState candidate, RouteState? best, bool longest)
        => best is not { } current
            || (longest ? candidate.Distance > current.Distance : candidate.Distance < current.Distance)
            || (candidate.Distance == current.Distance && candidate.Order < current.Order);

    private static List<T> CreateRoute<T>((List<T> Cities, BigInteger Order, float Distance) result) where T : class
    {
        var route = new List<T>(result.Cities);
        var order = result.Order;
        for (var i = route.Count - 1; i >= 0; i--)
        {
            order = BigInteger.DivRem(order, route.Count, out var city);
            route[i] = result.Cities[(int)city];
        }

        return route;
    }

    private readonly record struct RouteState(float Distance, BigInteger Order);

    private static Dictionary<(T From, T To), Road<T>> CreateRoadLookup<T>(IReadOnlyCollection<Road<T>> roads) where T : class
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
