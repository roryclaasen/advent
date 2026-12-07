// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System.Linq;

[TestClass]
public sealed class OrthogonalPolygonTests
{
    private static readonly IntVector2[] ExampleVertices =
    [
        new(7, 1), new(11, 1), new(11, 7), new(9, 7),
        new(9, 5), new(2, 5), new(2, 3), new(7, 3),
    ];

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ContainsRectangleMatchesEveryRectangleInTheExample(bool reverse)
    {
        string[] tiles =
        [
            "..............",
            ".......#XXX#..",
            ".......XXXXX..",
            "..#XXXX#XXXX..",
            "..XXXXXXXXXX..",
            "..#XXXXXX#XX..",
            ".........XXX..",
            ".........#X#..",
            "..............",
        ];
        var vertices = reverse ? ExampleVertices.Reverse().ToArray() : ExampleVertices;
        var polygon = new OrthogonalPolygon(vertices);
        for (var minY = 0; minY < tiles.Length; minY++)
        {
            for (var maxY = minY; maxY < tiles.Length; maxY++)
            {
                for (var minX = 0; minX < tiles[0].Length; minX++)
                {
                    for (var maxX = minX; maxX < tiles[0].Length; maxX++)
                    {
                        var expected = true;
                        for (var y = minY; y <= maxY && expected; y++)
                        {
                            for (var x = minX; x <= maxX && expected; x++)
                            {
                                expected = tiles[y][x] != '.';
                            }
                        }

                        var corner1 = new IntVector2(minX, minY);
                        var corner2 = new IntVector2(maxX, maxY);
                        Assert.AreEqual(expected, polygon.ContainsRectangle(corner1, corner2), $"Rectangle {corner1} to {corner2}");
                    }
                }
            }
        }
    }

    [TestMethod]
    [DataRow(7, 3, 11, 1, true)]
    [DataRow(9, 7, 9, 5, true)]
    [DataRow(9, 5, 2, 3, true)]
    [DataRow(7, 1, 11, 7, false)]
    [DataRow(2, 5, 11, 1, false)]
    public void ContainsRectangleHandlesThePublishedCandidates(int x1, int y1, int x2, int y2, bool expected)
    {
        var polygon = new OrthogonalPolygon(ExampleVertices);
        Assert.AreEqual(expected, polygon.ContainsRectangle(new IntVector2(x1, y1), new IntVector2(x2, y2)));
    }
}
