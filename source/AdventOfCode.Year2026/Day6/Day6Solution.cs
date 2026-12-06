// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2026, 6, "Obscured Airfield")]
public sealed partial class Day6Solution : IProblemSolver
{
    public int LightIdToFind { get; internal set; } = 2026;

    public IntVector2 Light1Position { get; internal set; } = new(47, 30);

    public IntVector2 Light2Position { get; internal set; } = new(29, 59);

    public IntVector2 Light3Position { get; internal set; } = new(56, 35);

    public object? PartOne(string input)
    {
        var connections = ParseInput(input);
        var boundary = connections.Where(pair => pair.Value.Count < 4).Select(pair => pair.Key);
        var distances = GetDistances(connections, boundary);
        var maximumDistance = distances.Values.Max();
        return distances.Single(pair => pair.Value == maximumDistance).Key;
    }

    public object? PartTwo(string input)
    {
        var connections = ParseInput(input);
        var corners = connections.Where(pair => pair.Value.Count == 2).Select(pair => pair.Key).ToArray();
        var firstCorner = corners[0];
        var firstDistances = GetDistances(connections, [firstCorner]);
        var secondCorner = corners.Where(light => light != firstCorner).MinBy(light => firstDistances[light]);
        var secondDistances = GetDistances(connections, [secondCorner]);
        var sideLength = firstDistances[secondCorner];
        var origin = GetPosition(1);

        foreach (var swapAxes in new[] { false, true })
        {
            foreach (var xDirection in new[] { -1, 1 })
            {
                foreach (var yDirection in new[] { -1, 1 })
                {
                    if (Transform(2) != this.Light2Position || Transform(3) != this.Light3Position)
                    {
                        continue;
                    }

                    var target = Transform(this.LightIdToFind);
                    return $"{target.X},{target.Y}";

                    IntVector2 Transform(int light)
                    {
                        var position = GetPosition(light);
                        var x = position.X - origin.X;
                        var y = position.Y - origin.Y;

                        return this.Light1Position.Add(xDirection * (swapAxes ? y : x), yDirection * (swapAxes ? x : y));
                    }
                }
            }
        }

        throw new InvalidOperationException("No grid orientation matches the coordinates of lights 1, 2, and 3.");

        IntVector2 GetPosition(int light)
        {
            var x = (firstDistances[light] - secondDistances[light] + sideLength) / 2;
            return new IntVector2(x, firstDistances[light] - x);
        }
    }

    private static Dictionary<int, int> GetDistances(Dictionary<int, HashSet<int>> connections, IEnumerable<int> startingLights)
    {
        var distances = new Dictionary<int, int>();
        var pending = new Queue<int>();
        foreach (var light in startingLights)
        {
            distances.Add(light, 0);
            pending.Enqueue(light);
        }

        while (pending.TryDequeue(out var light))
        {
            foreach (var neighbor in connections[light])
            {
                if (distances.TryAdd(neighbor, distances[light] + 1))
                {
                    pending.Enqueue(neighbor);
                }
            }
        }

        return distances;
    }

    private static Dictionary<int, HashSet<int>> ParseInput(string input)
    {
        var connections = new Dictionary<int, HashSet<int>>();
        foreach (var line in input.EnumerateLines())
        {
            var separator = line.IndexOf('-');
            var light = int.Parse(line[..separator]);

            var neighborList = line[(separator + 1)..];
            foreach (var neighbor in neighborList.Split(','))
            {
                var neighborId = neighborList[neighbor];
                if (neighborId.IsEmpty)
                {
                    continue;
                }

                var other = int.Parse(neighborId);
                AddConnection(light, other);
                AddConnection(other, light);
            }
        }

        return connections;

        void AddConnection(int light, int neighbor)
        {
            if (!connections.TryGetValue(light, out var neighbors))
            {
                neighbors = [];
                connections.Add(light, neighbors);
            }

            neighbors.Add(neighbor);
        }
    }
}
