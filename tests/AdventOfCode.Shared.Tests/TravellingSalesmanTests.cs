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
        List<TravellingSalesmanByRoadDistance.Road<string>> longestRoads = [new("a", "b", float.MinValue)];
        List<TravellingSalesmanByRoadDistance.Road<string>> shortestRoads = [new("a", "b", float.MaxValue)];
        Assert.AreSequenceEqual(["a", "b"], TravellingSalesmanByRoadDistance.SolveLongest(longestRoads, "a", "b"));
        Assert.AreSequenceEqual(["a", "b"], TravellingSalesmanByRoadDistance.SolveShortest(shortestRoads, "a", "b"));
        Assert.ThrowsExactly<InvalidOperationException>(() => TravellingSalesmanByRoadDistance.SolveShortest(shortestRoads, "a", "a"));
    }

    private static List<TravellingSalesmanByRoadDistance.Road<string>> CreateRoads()
        => [new("a", "b", 1), new("a", "c", 10), new("b", "c", 2), new("c", "b", 20), new("b", "d", 30), new("c", "d", 3)];
}
