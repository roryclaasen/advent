// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;
using System.Collections.Generic;
using System.Linq;

[TestClass]
public sealed class TravellingSalesmanTests
{
    [TestMethod]
    public void SolversChooseShortestAndLongestDirectedRoutesWithFixedEndpoints()
    {
        var roads = CreateRoads();

        Assert.AreSequenceEqual(["a", "b", "c", "d"], TravellingSalesmanByRoadDistance.SolveShortest(roads, "a", "d"));
        Assert.AreSequenceEqual(["a", "c", "b", "d"], TravellingSalesmanByRoadDistance.SolveLongest(roads, "a", "d"));

        List<string> route = ["a", "b", "c", "d"];
        var roadRoute = TravellingSalesmanByRoadDistance.CityRouteToRoadRoute(route, roads);
        Assert.AreSequenceEqual([1f, 2f, 3f], roadRoute.Select(static r => r.Distance));
    }

    [TestMethod]
    public void RoadLookupPreservesTheFirstDuplicateAndReportsMissingRoads()
    {
        var roads = CreateRoads();
        roads.Add(new("a", "b", 100));
        List<string> route = ["a", "b"];
        var road = Assert.ContainsSingle(TravellingSalesmanByRoadDistance.CityRouteToRoadRoute(route, roads));
        Assert.AreEqual(1f, road.Distance);

        List<string> missingRoute = ["d", "a"];
        Assert.ThrowsExactly<ArgumentException>(() => TravellingSalesmanByRoadDistance.CityRouteToRoadRoute(missingRoute, roads));
    }

    [TestMethod]
    public void SolversAcceptExtremeDistancesAndRejectImpossibleEndpoints()
    {
        List<Road<string>> longestRoads = [new("a", "b", float.MinValue)];
        List<Road<string>> shortestRoads = [new("a", "b", float.MaxValue)];
        Assert.AreSequenceEqual(["a", "b"], TravellingSalesmanByRoadDistance.SolveLongest(longestRoads, "a", "b"));
        Assert.AreSequenceEqual(["a", "b"], TravellingSalesmanByRoadDistance.SolveShortest(shortestRoads, "a", "b"));
        Assert.ThrowsExactly<InvalidOperationException>(() => TravellingSalesmanByRoadDistance.SolveShortest(shortestRoads, "a", "a"));
    }

    [TestMethod]
    [DataRow(0, 1f)]
    [DataRow(7, 1f)]
    [DataRow(23, 1f)]
    [DataRow(7, 0.1f)]
    public void SolversMatchExhaustiveSearchWithOptionalEndpointsAndNegativeDistances(int seed, float scale)
    {
        string[] cities = ["a", "b", "c", "d", "e", "f"];
        var random = new Random(seed);
        var roads = cities.SelectMany(from => cities
            .Where(to => to != from)
            .Select(to => new Road<string>(from, to, random.Next(-20, 21) * scale)))
            .ToList();
        roads.Add(new("a", "b", 1000));

        (string? Start, string? End)[] endpoints = [(null, null), ("b", null), (null, "e"), ("b", "e")];
        foreach (var (start, end) in endpoints)
        {
            List<string>? shortest = null;
            List<string>? longest = null;
            var shortestDistance = 0f;
            var longestDistance = 0f;
            foreach (var route in cities.EnumeratePermutations(start, end))
            {
                var distance = 0f;
                foreach (var road in TravellingSalesmanByRoadDistance.CityRouteToRoadRoute(route, roads))
                {
                    distance += road.Distance;
                }

                if (shortest is null || distance < shortestDistance)
                {
                    shortest = route;
                    shortestDistance = distance;
                }

                if (longest is null || distance > longestDistance)
                {
                    longest = route;
                    longestDistance = distance;
                }
            }

            Assert.AreSequenceEqual(shortest, TravellingSalesmanByRoadDistance.SolveShortest(roads, start, end));
            Assert.AreSequenceEqual(longest, TravellingSalesmanByRoadDistance.SolveLongest(roads, start, end));
            Assert.AreEqual(shortestDistance, TravellingSalesmanByRoadDistance.SolveShortestDistance(roads, start, end));
            Assert.AreEqual(longestDistance, TravellingSalesmanByRoadDistance.SolveLongestDistance(roads, start, end));
        }
    }

    [TestMethod]
    [DataRow(1f)]
    [DataRow(0.5f)]
    public void SolversPreserveInputOrderForTiesWithoutEnumeratingEveryPermutation(float distance)
    {
        var cities = Enumerable.Range(0, 12).Select(static i => $"city{i}").ToList();
        var roads = cities.SelectMany(from => cities
            .Where(to => to != from)
            .Select(to => new Road<string>(from, to, distance)))
            .ToList();

        Assert.AreSequenceEqual(cities, TravellingSalesmanByRoadDistance.SolveShortest(roads));
        Assert.AreSequenceEqual(cities, TravellingSalesmanByRoadDistance.SolveLongest(roads));
    }

    [TestMethod]
    public void SolversHandleEmptyAndSingleCityRoutesAndRejectUnknownEndpoints()
    {
        List<Road<string>> empty = [];
        List<Road<string>> single = [new("a", "a", 42)];

        Assert.IsEmpty(TravellingSalesmanByRoadDistance.SolveShortest(empty));
        Assert.AreEqual(0f, TravellingSalesmanByRoadDistance.SolveLongestDistance(empty));
        Assert.AreSequenceEqual(["a"], TravellingSalesmanByRoadDistance.SolveLongest(single, "a", "a"));
        Assert.AreEqual(0f, TravellingSalesmanByRoadDistance.SolveShortestDistance(single));
        Assert.ThrowsExactly<ArgumentException>(() => TravellingSalesmanByRoadDistance.SolveShortest(single, start: "missing"));
        Assert.ThrowsExactly<ArgumentException>(() => TravellingSalesmanByRoadDistance.SolveLongest(single, end: "missing"));

        List<Road<string>> missingRoad = [new("a", "b", 1), new("b", "c", 2)];
        Assert.ThrowsExactly<ArgumentException>(() => TravellingSalesmanByRoadDistance.SolveShortest(missingRoad, "c", "a"));
    }

    [TestMethod]
    public void SolversAccumulateFloatingPointDistancesInRouteOrder()
    {
        List<Road<string>> roads =
        [
            new("a", "b", 1e20f), new("a", "c", 1e20f),
            new("b", "c", -1e20f), new("c", "b", 1),
            new("b", "d", -1e20f), new("c", "d", 1)
        ];

        Assert.AreSequenceEqual(["a", "c", "b", "d"], TravellingSalesmanByRoadDistance.SolveShortest(roads, "a", "d"));
        Assert.AreEqual(0f, TravellingSalesmanByRoadDistance.SolveShortestDistance(roads, "a", "d"));
        Assert.AreSequenceEqual(["a", "b", "c", "d"], TravellingSalesmanByRoadDistance.SolveLongest(roads, "a", "d"));
        Assert.AreEqual(1f, TravellingSalesmanByRoadDistance.SolveLongestDistance(roads, "a", "d"));
    }

    [TestMethod]
    public void SolversPreserveTheFirstRouteWhenRoundingMakesDifferentPrefixesTie()
    {
        string[] cities = ["a", "b", "c", "d", "e"];
        var roads = cities.SelectMany(from => cities
            .Where(to => to != from)
            .Select(to => new Road<string>(from, to, to == "e" ? 1e20f : 1)))
            .ToList();
        roads[roads.FindIndex(static road => road.From == "c" && road.To == "b")] = new("c", "b", 0);
        roads[roads.FindIndex(static road => road.From == "b" && road.To == "d")] = new("b", "d", 0);

        Assert.AreSequenceEqual(cities, TravellingSalesmanByRoadDistance.SolveShortest(roads, "a", "e"));
        Assert.AreSequenceEqual(cities, TravellingSalesmanByRoadDistance.SolveLongest(roads, "a", "e"));
    }

    [TestMethod]
    public void SolversPreserveFloatingPointOverflowComparisons()
    {
        List<Road<string>> roads =
        [
            new("a", "b", float.MaxValue), new("a", "c", float.MaxValue),
            new("b", "c", float.MaxValue), new("c", "b", -float.MaxValue),
            new("b", "d", float.MaxValue), new("c", "d", float.NegativeInfinity)
        ];

        Assert.AreSequenceEqual(["a", "b", "c", "d"], TravellingSalesmanByRoadDistance.SolveShortest(roads, "a", "d"));
        Assert.AreSequenceEqual(["a", "b", "c", "d"], TravellingSalesmanByRoadDistance.SolveLongest(roads, "a", "d"));
        Assert.IsTrue(float.IsNaN(TravellingSalesmanByRoadDistance.SolveShortestDistance(roads, "a", "d")));
    }

    [TestMethod]
    public void CycleSolversIncludeTheDirectedReturnRoadWhenChoosingTheBestRoute()
    {
        List<Road<string>> roads =
        [
            new("a", "b", 10), new("b", "c", 10), new("c", "a", -100),
            new("a", "c", 1), new("c", "b", 1), new("b", "a", 1),
            new("c", "a", 1000)
        ];

        Assert.AreEqual(-80f, TravellingSalesmanCycleByRoadDistance.SolveShortestDistance(roads));
        Assert.AreEqual(3f, TravellingSalesmanCycleByRoadDistance.SolveLongestDistance(roads));
    }

    [TestMethod]
    [DataRow(7, 1f)]
    [DataRow(23, 1f)]
    [DataRow(7, 0.1f)]
    public void CycleSolversMatchExhaustiveSearchWithNegativeAndFractionalDistances(int seed, float scale)
    {
        string[] cities = ["a", "b", "c", "d", "e"];
        var random = new Random(seed);
        var roads = cities.SelectMany(from => cities
            .Where(to => to != from)
            .Select(to => new Road<string>(from, to, random.Next(-20, 21) * scale)))
            .ToList();
        var distances = cities.EnumeratePermutations(start: cities[0])
            .Select(route =>
            {
                route.Add(route[0]);
                var distance = 0f;
                foreach (var road in TravellingSalesmanByRoadDistance.CityRouteToRoadRoute(route, roads))
                {
                    distance += road.Distance;
                }

                return distance;
            })
            .ToArray();

        Assert.AreEqual(distances.Min(), TravellingSalesmanCycleByRoadDistance.SolveShortestDistance(roads));
        Assert.AreEqual(distances.Max(), TravellingSalesmanCycleByRoadDistance.SolveLongestDistance(roads));
    }

    [TestMethod]
    public void CycleSolversHandleSmallInputsAndRequireReturnRoads()
    {
        List<Road<string>> empty = [];
        List<Road<string>> single = [new("a", "a", 42)];
        List<Road<string>> pair = [new("a", "b", -5), new("b", "a", -7)];
        List<Road<string>> missingReturn = [new("a", "b", 1)];

        Assert.AreEqual(0f, TravellingSalesmanCycleByRoadDistance.SolveShortestDistance(empty));
        Assert.AreEqual(0f, TravellingSalesmanCycleByRoadDistance.SolveLongestDistance(single));
        Assert.AreEqual(-12f, TravellingSalesmanCycleByRoadDistance.SolveShortestDistance(pair));
        Assert.AreEqual(-12f, TravellingSalesmanCycleByRoadDistance.SolveLongestDistance(pair));
        Assert.ThrowsExactly<ArgumentException>(() => TravellingSalesmanCycleByRoadDistance.SolveLongestDistance(missingReturn));
    }

    private static List<Road<string>> CreateRoads() => [
        new("a", "b", 1),
        new("a", "c", 10),
        new("b", "c", 2),
        new("c", "b", 20),
        new("b", "d", 30),
        new("c", "d", 3)];
}
