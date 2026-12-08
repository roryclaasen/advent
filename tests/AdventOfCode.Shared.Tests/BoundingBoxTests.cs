// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;
using System.Collections.Generic;

[TestClass]
public sealed class BoundingBoxTests
{
    [TestMethod]
    public void ConstructorsAgreeOnExtentsAndValueEquality()
    {
        var box = new BoundingBox(-2, 3, 5, 7);
        var fromPosition = new BoundingBox(new IntVector2(-2, 3), 5, 7);
        var fromCorners = new BoundingBox(new IntVector2(-2, 3), new IntVector2(3, 10));
        var (min, max) = box;

        Assert.AreEqual(new IntVector2(-2, 3), min);
        Assert.AreEqual(new IntVector2(3, 10), max);
        Assert.AreEqual(5, box.Width);
        Assert.AreEqual(7, box.Height);
        Assert.AreEqual(35L, box.Area);
        Assert.IsTrue(box == fromPosition);
        Assert.IsTrue(box == fromCorners);
        Assert.IsTrue(box != new BoundingBox(5, 7));
        Assert.HasCount(1, new HashSet<BoundingBox> { box, fromPosition, fromCorners });
        Assert.AreEqual(new BoundingBox(IntVector2.Zero, new IntVector2(5, 7)), new BoundingBox(5, 7));
    }

    [TestMethod]
    public void DeconstructReturnsPositionAndDimensionsRatherThanMaximumCoordinates()
    {
        var box = new BoundingBox(new IntVector2(-2, 3), new IntVector2(3, 10));

        var (x, y, width, height) = box;

        Assert.AreEqual(-2, x);
        Assert.AreEqual(3, y);
        Assert.AreEqual(5, width);
        Assert.AreEqual(7, height);
    }

    [TestMethod]
    public void ConstructorsRejectNegativeDimensionsAndReversedCorners()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BoundingBox(-1, 2));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BoundingBox(2, -1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BoundingBox(new IntVector2(2, 0), new IntVector2(1, 1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BoundingBox(new IntVector2(0, 2), new IntVector2(1, 1)));
    }

    [TestMethod]
    [DataRow(-2, 3, true)]
    [DataRow(2, 9, true)]
    [DataRow(3, 3, false)]
    [DataRow(-2, 10, false)]
    [DataRow(-3, 3, false)]
    [DataRow(-2, 2, false)]
    public void ContainsUsesInclusiveMinimumAndExclusiveMaximum(int x, int y, bool expected)
    {
        var box = new BoundingBox(-2, 3, 5, 7);
        Assert.AreEqual(expected, box.Contains(x, y));
        Assert.AreEqual(expected, box.Contains(new IntVector2(x, y)));
    }

    [TestMethod]
    public void BoxContainmentChecksAllEdgesAndAllowsEqualBounds()
    {
        var outer = new BoundingBox(2, 3, 6, 7);
        var inner = new BoundingBox(3, 4, 2, 3);

        Assert.IsTrue(outer.Contains(outer));
        Assert.IsTrue(outer.Contains(inner));
        Assert.IsTrue(inner.WithinBounds(outer));
        Assert.IsTrue(inner.WithinBounds(outer.Min, outer.Max));
        Assert.IsTrue(inner.WithinBounds(outer.Min, outer.Width, outer.Height));
        Assert.IsTrue(inner.WithinBounds(8, 10));
        Assert.IsFalse(outer.WithinBounds(inner));
        Assert.IsFalse(outer.Contains(new BoundingBox(1, 4, 2, 2)));
        Assert.IsFalse(outer.Contains(new BoundingBox(3, 2, 2, 2)));
        Assert.IsFalse(outer.Contains(new BoundingBox(7, 4, 2, 2)));
        Assert.IsFalse(outer.Contains(new BoundingBox(3, 9, 2, 2)));
        Assert.IsTrue(outer.Contains(new BoundingBox(8, 10, 0, 0)));
        Assert.IsFalse(outer.Contains(new BoundingBox(9, 10, 0, 0)));
    }

    [TestMethod]
    [DataRow(3, 1, 4, 4, true)]
    [DataRow(1, 3, 4, 4, true)]
    [DataRow(2, 4, 1, 1, true)]
    [DataRow(5, 3, 2, 2, false)]
    [DataRow(1, 7, 2, 2, false)]
    [DataRow(5, 7, 2, 2, false)]
    [DataRow(8, 9, 2, 2, false)]
    [DataRow(2, 4, 0, 1, false)]
    [DataRow(2, 4, 1, 0, false)]
    [DataRow(0, 4, 6, 1, true)]
    public void IntersectsRequiresPositiveSharedArea(int x, int y, int width, int height, bool expected)
    {
        var box = new BoundingBox(1, 3, 4, 4);
        var other = new BoundingBox(x, y, width, height);

        Assert.AreEqual(expected, box.Intersects(other));
        Assert.AreEqual(expected, other.Intersects(box));
        if (expected)
        {
            var intersection = box.Intersection(other);
            Assert.IsFalse(intersection.IsEmpty);
            Assert.IsTrue(box.Contains(intersection));
            Assert.IsTrue(other.Contains(intersection));
            Assert.AreEqual(intersection, other.Intersection(box));
        }
        else
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => box.Intersection(other));
        }
    }

    [TestMethod]
    public void IntersectionAndUnionComputeExactExtents()
    {
        var box = new BoundingBox(1, 3, 4, 4);
        var other = new BoundingBox(3, 1, 4, 4);

        Assert.AreEqual(new BoundingBox(3, 3, 2, 2), box.Intersection(other));
        Assert.AreEqual(new BoundingBox(1, 1, 6, 6), box.Union(other));
        Assert.AreEqual(box.Union(other), other.Union(box));
        Assert.AreEqual(box, box.Intersection(box));
        Assert.AreEqual(box, box.Union(new BoundingBox(2, 4, 1, 1)));
        Assert.AreEqual(new BoundingBox(1, 3, 10, 8), box.Union(new BoundingBox(9, 9, 2, 2)));
    }

    [TestMethod]
    public void EmptyBoxesHaveNoAreaAndDoNotExpandUnions()
    {
        var empty = default(BoundingBox);
        var line = new BoundingBox(100, 100, 0, 10);
        var box = new BoundingBox(2, 3, 4, 5);

        Assert.IsTrue(empty.IsEmpty);
        Assert.IsTrue(line.IsEmpty);
        Assert.AreEqual(0L, line.Area);
        Assert.IsFalse(empty.Contains(IntVector2.Zero));
        Assert.IsFalse(line.Contains(100, 100));
        Assert.IsFalse(empty.Intersects(empty));
        Assert.AreEqual(box, box.Union(line));
        Assert.AreEqual(box, line.Union(box));
        Assert.AreEqual(line, empty.Union(line));
    }

    [TestMethod]
    public void LargeCoordinatesPreservePrecision()
    {
        var box = new BoundingBox(int.MaxValue - 2, int.MinValue, 2, int.MaxValue);
        Assert.IsTrue(box.Contains(int.MaxValue - 1, int.MinValue));
        Assert.IsFalse(box.Contains(int.MaxValue, int.MinValue));
        Assert.AreEqual(2L * int.MaxValue, box.Area);
        Assert.AreEqual((long)int.MaxValue * int.MaxValue, new BoundingBox(int.MaxValue, int.MaxValue).Area);

        var left = new BoundingBox(int.MinValue, 0, 1, 1);
        var right = new BoundingBox(int.MaxValue - 1, 0, 1, 1);
        Assert.IsFalse(left.Intersects(right));
    }
}
