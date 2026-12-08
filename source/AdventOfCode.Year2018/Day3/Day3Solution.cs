// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2018;

using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2018, 3, "No Matter How You Slice It")]
public sealed partial class Day3Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var fabric = new Dictionary<IntVector2, int>();
        foreach (var claim in ParseInput(input).Values)
        {
            for (var y = claim.Min.Y; y < claim.Max.Y; y++)
            {
                for (var x = claim.Min.X; x < claim.Max.X; x++)
                {
                    var position = new IntVector2(x, y);
                    fabric[position] = fabric.GetValueOrDefault(position) + 1;
                }
            }
        }

        return fabric.Values.Count(count => count >= 2);
    }

    public object? PartTwo(string input)
    {
        var claims = ParseInput(input);
        return claims.Single(claim => !claims.Any(other => other.Key != claim.Key && claim.Value.Intersects(other.Value))).Key;
    }

    private static Dictionary<int, BoundingBox> ParseInput(string input)
    {
        var dictionary = new Dictionary<int, BoundingBox>();
        foreach (var line in input.Lines())
        {
            var lineParts = line.Spaces().ToArray();
            var id = int.Parse(lineParts[0][1..]);
            var (x, y) = lineParts[2][..^1].Split(',').Select(int.Parse).ToArray();
            var (width, height) = lineParts[3].Split('x').Select(int.Parse).ToArray();

            dictionary.Add(id, new BoundingBox(x, y, width, height));
        }

        return dictionary;
    }
}
