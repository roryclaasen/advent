// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;

/// <summary>Tracks disjoint components using union by rank and path halving for efficient connectivity queries and merges.</summary>
public sealed class UnionFind
{
    private readonly int[] parent;
    // Rank is at most log2(size), so one byte covers any array length.
    private readonly byte[] rank;

    /// <summary>Initializes <paramref name="size"/> items, each in its own component.</summary>
    public UnionFind(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size, nameof(size));

        this.parent = new int[size];
        this.rank = new byte[size];
        for (var i = 0; i < size; i++)
        {
            this.parent[i] = i;
        }
    }

    /// <summary>Finds the representative of the component containing <paramref name="x"/>, shortening parent paths along the way.</summary>
    public int Find(int x)
    {
        while (this.parent[x] != x)
        {
            this.parent[x] = this.parent[this.parent[x]];
            x = this.parent[x];
        }

        return x;
    }

    /// <summary>Merges the components containing <paramref name="x"/> and <paramref name="y"/> if they are not already connected.</summary>
    public void Union(int x, int y) => this.TryUnion(x, y);

    /// <summary>Merges the components containing <paramref name="x"/> and <paramref name="y"/>.</summary>
    /// <returns>True if the components were merged; false if they were already connected.</returns>
    public bool TryUnion(int x, int y)
    {
        var rootX = this.Find(x);
        var rootY = this.Find(y);

        if (rootX == rootY)
        {
            return false;
        }

        if (this.rank[rootX] < this.rank[rootY])
        {
            this.parent[rootX] = rootY;
        }
        else if (this.rank[rootX] > this.rank[rootY])
        {
            this.parent[rootY] = rootX;
        }
        else
        {
            this.parent[rootY] = rootX;
            this.rank[rootX]++;
        }

        return true;
    }
}
