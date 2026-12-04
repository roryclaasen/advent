// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System.Collections.Generic;

/// <summary>Finds closed routes through a complete directed road network.</summary>
/// <remarks>Empty and single-city inputs have distance zero. Duplicate roads use the first distance.</remarks>
public static class TravellingSalesmanCycleByRoadDistance
{
    /// <summary>Returns the longest directed cycle visiting every city once and returning to the first city in the input.</summary>
    public static float SolveLongestDistance<T>(IReadOnlyCollection<Road<T>> roads) where T : class
        => TravellingSalesmanByRoadDistance.SolveCycleDistance(roads, longest: true);

    /// <summary>Returns the shortest directed cycle visiting every city once and returning to the first city in the input.</summary>
    public static float SolveShortestDistance<T>(IReadOnlyCollection<Road<T>> roads) where T : class
        => TravellingSalesmanByRoadDistance.SolveCycleDistance(roads, longest: false);
}
