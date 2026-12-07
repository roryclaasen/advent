// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Indexes integer points inside a simple axis-aligned polygon, including its boundary.</summary>
/// <remarks>Precomputes a compressed grid whose size depends on the distinct vertex coordinates, not their magnitude.</remarks>
public sealed class OrthogonalPolygon
{
    private readonly int[] xs;
    private readonly int[] ys;
    private readonly int[,] outsideCounts;

    /// <summary>Connects consecutive vertices and closes the polygon from the last vertex to the first.</summary>
    public OrthogonalPolygon(ReadOnlySpan<IntVector2> vertices)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(vertices.Length, 4);

        var points = vertices.ToArray();
        this.xs = CompressCoordinates(points.Select(static point => point.X));
        this.ys = CompressCoordinates(points.Select(static point => point.Y));

        var vertical = new List<(int X, int MinY, int MaxY)>();
        var horizontal = new List<(int Y, int MinX, int MaxX)>();
        for (var i = 0; i < points.Length; i++)
        {
            var start = points[i];
            var end = points[(i + 1) % points.Length];
            if (start.X == end.X)
            {
                vertical.Add((Array.BinarySearch(this.xs, start.X), Math.Min(start.Y, end.Y), Math.Max(start.Y, end.Y)));
            }
            else if (start.Y == end.Y)
            {
                horizontal.Add((start.Y, Array.BinarySearch(this.xs, Math.Min(start.X, end.X)), Array.BinarySearch(this.xs, Math.Max(start.X, end.X))));
            }
            else
            {
                throw new ArgumentException("Polygon edges must be horizontal or vertical.", nameof(vertices));
            }
        }

        vertical.Sort(static (left, right) => left.X.CompareTo(right.X));
        this.outsideCounts = new int[this.ys.Length + 1, this.xs.Length + 1];
        var changes = new int[this.xs.Length + 1];
        for (var y = 0; y < this.ys.Length; y++)
        {
            Array.Clear(changes);
            var intervalStart = -1;
            foreach (var edge in vertical)
            {
                if (this.ys[y] < edge.MinY || this.ys[y] > edge.MaxY)
                {
                    continue;
                }

                changes[edge.X]++;
                changes[edge.X + 1]--;
                if (this.ys[y] == edge.MaxY)
                {
                    continue;
                }

                // Half-open vertical edges pair up the inside intervals on this row.
                if (intervalStart < 0)
                {
                    intervalStart = edge.X;
                }
                else
                {
                    changes[intervalStart]++;
                    changes[edge.X + 1]--;
                    intervalStart = -1;
                }
            }

            foreach (var edge in horizontal)
            {
                if (this.ys[y] == edge.Y)
                {
                    changes[edge.MinX]++;
                    changes[edge.MaxX + 1]--;
                }
            }

            var coverage = 0;
            var outsideInRow = 0;
            for (var x = 0; x < this.xs.Length; x++)
            {
                coverage += changes[x];
                if (coverage == 0)
                {
                    outsideInRow++;
                }

                this.outsideCounts[y + 1, x + 1] = this.outsideCounts[y, x + 1] + outsideInRow;
            }
        }
    }

    /// <summary>Returns whether every integer point in the inclusive rectangle is inside or on the polygon.</summary>
    public bool ContainsRectangle(IntVector2 corner1, IntVector2 corner2)
    {
        var minX = Math.Min(corner1.X, corner2.X);
        var maxX = Math.Max(corner1.X, corner2.X);
        var minY = Math.Min(corner1.Y, corner2.Y);
        var maxY = Math.Max(corner1.Y, corner2.Y);
        if (minX < this.xs[0] || maxX > this.xs[^1] || minY < this.ys[0] || maxY > this.ys[^1])
        {
            return false;
        }

        var left = FindCoordinate(this.xs, minX);
        var right = FindCoordinate(this.xs, maxX) + 1;
        var top = FindCoordinate(this.ys, minY);
        var bottom = FindCoordinate(this.ys, maxY) + 1;
        return this.outsideCounts[bottom, right] - this.outsideCounts[top, right]
            - this.outsideCounts[bottom, left] + this.outsideCounts[top, left] == 0;
    }

    private static int[] CompressCoordinates(IEnumerable<int> coordinates)
    {
        var sorted = coordinates.Distinct().Order().ToArray();
        var compressed = new List<int>(sorted.Length * 2);
        for (var i = 0; i < sorted.Length; i++)
        {
            if (i > 0 && (long)sorted[i] - sorted[i - 1] > 1)
            {
                // One integer represents each gap; containment is constant until the next edge.
                compressed.Add(sorted[i - 1] + 1);
            }

            compressed.Add(sorted[i]);
        }

        return [.. compressed];
    }

    private static int FindCoordinate(int[] coordinates, int value)
    {
        var index = Array.BinarySearch(coordinates, value);
        return index >= 0 ? index : ~index - 1;
    }
}
