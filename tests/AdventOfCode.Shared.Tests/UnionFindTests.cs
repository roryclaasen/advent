// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;

[TestClass]
public sealed class UnionFindTests
{
    [TestMethod]
    public void UnionMergesComponentsTransitivelyWithoutChangingOtherComponents()
    {
        var sets = new UnionFind(8);
        sets.Union(0, 1);
        sets.Union(2, 3);
        sets.Union(4, 5);
        sets.Union(6, 7);
        sets.Union(0, 2);
        sets.Union(4, 6);

        Assert.AreEqual(sets.Find(0), sets.Find(3));
        Assert.AreEqual(sets.Find(4), sets.Find(7));
        Assert.AreNotEqual(sets.Find(0), sets.Find(4));

        sets.Union(3, 7);
        sets.Union(7, 3);
        sets.Union(5, 5);
        var root = sets.Find(0);
        for (var i = 0; i < 8; i++)
        {
            Assert.AreEqual(root, sets.Find(i));
            Assert.AreEqual(root, sets.Find(i));
        }
    }

    [TestMethod]
    public void TryUnionReportsWhetherComponentsWereMerged()
    {
        var sets = new UnionFind(5);

        Assert.IsTrue(sets.TryUnion(0, 1));
        Assert.IsTrue(sets.TryUnion(2, 3));
        Assert.IsTrue(sets.TryUnion(1, 3));
        Assert.AreEqual(sets.Find(0), sets.Find(3));

        Assert.IsFalse(sets.TryUnion(0, 2));
        Assert.IsFalse(sets.TryUnion(3, 1));
        Assert.IsFalse(sets.TryUnion(4, 4));
        Assert.AreNotEqual(sets.Find(0), sets.Find(4));

        Assert.IsTrue(sets.TryUnion(3, 4));
        Assert.AreEqual(sets.Find(0), sets.Find(4));
    }

    [TestMethod]
    public void UnionFindRejectsNegativeSizes()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => new UnionFind(-1));
    }
}
