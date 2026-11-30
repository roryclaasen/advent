// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;

public sealed class UnionFind
{
    private readonly int[] parent;
    // Rank is at most log2(size), so one byte covers any array length.
    private readonly byte[] rank;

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

    public int Find(int x)
    {
        while (this.parent[x] != x)
        {
            this.parent[x] = this.parent[this.parent[x]];
            x = this.parent[x];
        }

        return x;
    }

    public void Union(int x, int y)
    {
        var rootX = this.Find(x);
        var rootY = this.Find(y);

        if (rootX == rootY)
        {
            return;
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
    }
}
