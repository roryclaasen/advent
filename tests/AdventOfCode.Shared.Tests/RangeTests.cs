// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;
using System.Collections.Generic;
using System.Linq;

[TestClass]
public sealed class RangeTests
{
    [TestMethod]
    public void RangeEnumeratorIncludesSignedLimitsWithoutOverflow()
    {
        var lower = new RangeEnumerator<int>(int.MinValue, int.MinValue + 1);
        Assert.IsTrue(lower.MoveNext());
        Assert.AreEqual(int.MinValue, lower.Current);
        Assert.IsTrue(lower.MoveNext());
        Assert.AreEqual(int.MinValue + 1, lower.Current);
        Assert.IsFalse(lower.MoveNext());

        var upper = new RangeEnumerator<int>(int.MaxValue - 1, int.MaxValue);
        Assert.IsTrue(upper.MoveNext());
        Assert.AreEqual(int.MaxValue - 1, upper.Current);
        Assert.IsTrue(upper.MoveNext());
        Assert.AreEqual(int.MaxValue, upper.Current);
        Assert.IsFalse(upper.MoveNext());
        Assert.IsFalse(upper.MoveNext());
    }

    [TestMethod]
    public void RangeEnumeratorSupportsUnsignedZeroAndEmptyDescendingRanges()
    {
        var zero = new RangeEnumerator<uint>(0, 0);
        Assert.IsTrue(zero.MoveNext());
        Assert.AreEqual(0U, zero.Current);
        Assert.IsFalse(zero.MoveNext());

        var descending = new RangeEnumerator<uint>(2, 1);
        Assert.IsFalse(descending.MoveNext());
        Assert.IsFalse(descending.MoveNext());
    }

    [TestMethod]
    public void RangeEnumeratorResetRestartsAtTheFirstValue()
    {
        var enumerator = new RangeEnumerator<int>(3, 4);
        enumerator.Reset();
        Assert.IsTrue(enumerator.MoveNext());
        Assert.AreEqual(3, enumerator.Current);
        enumerator.Reset();
        Assert.IsTrue(enumerator.MoveNext());
        Assert.AreEqual(3, enumerator.Current);
        Assert.IsTrue(enumerator.MoveNext());
        Assert.AreEqual(4, enumerator.Current);
        Assert.IsFalse(enumerator.MoveNext());
        enumerator.Reset();
        Assert.IsTrue(enumerator.MoveNext());
        Assert.AreEqual(3, enumerator.Current);
    }

    [TestMethod]
    public void RangeEnumeratorStopsBeforeAFractionalEndpointAndRejectsStalledSteps()
    {
        var enumerator = new RangeEnumerator<double>(0.5, 1);
        Assert.IsTrue(enumerator.MoveNext());
        Assert.AreEqual(0.5, enumerator.Current);
        Assert.IsFalse(enumerator.MoveNext());

        var nan = new RangeEnumerator<double>(double.NaN, 1);
        Assert.IsFalse(nan.MoveNext());

        Assert.ThrowsExactly<InvalidOperationException>(static () =>
        {
            var large = new RangeEnumerator<double>(1e20, 1e21);
            large.MoveNext();
            large.MoveNext();
        });
    }

    [TestMethod]
    public void RangeToEnumerableStopsAtIntMaxValue()
    {
        Assert.AreSequenceEqual([int.MaxValue - 1, int.MaxValue], new Range(int.MaxValue - 1, int.MaxValue).ToEnumerable());
    }

    [TestMethod]
    public void SimpleRangeComputesLengthAndPreservesContainmentAndIntersection()
    {
        var range = new SimpleRange<int>(2, 5);
        var overlap = new SimpleRange<int>(4, 7);
        var separate = new SimpleRange<int>(8, 9);

        Assert.AreEqual(4, range.Length);
        Assert.AreEqual(1, default(SimpleRange<int>).Length);
        Assert.IsTrue(range.Contains(2));
        Assert.IsTrue(range.Contains(5));
        Assert.IsFalse(range.Contains(6));
        Assert.IsTrue(range.Contains(new SimpleRange<int>(3, 4)));
        Assert.IsTrue(range.Intersects(overlap));
        Assert.IsTrue(range.Intersects(new SimpleRange<int>(5, 6)));
        Assert.IsFalse(range.Intersects(separate));
        Assert.AreEqual(new SimpleRange<int>(4, 5), range.Intersection(overlap));
        Assert.AreEqual(new SimpleRange<int>(2, 7), range.Combine(overlap));
        Assert.AreEqual(new SimpleRange<int>(2, 9), range.Combine(separate));
        Assert.AreEqual(range, range.Combine(new SimpleRange<int>(3, 4)));
        Assert.ThrowsExactly<InvalidOperationException>(() => range.Intersection(separate));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new SimpleRange<int>(5, 2));
    }

    [TestMethod]
    public void SimpleRangeCanRepresentWideBoundsButRejectsLengthOverflow()
    {
        var range = new SimpleRange<int>(int.MinValue, int.MaxValue);
        Assert.IsTrue(range.Contains(0));
        Assert.ThrowsExactly<OverflowException>(() => _ = range.Length);

        var singleton = new SimpleRange<int>(int.MinValue, int.MinValue);
        var values = new List<int>();
        foreach (var value in singleton)
        {
            values.Add(value);
        }

        Assert.AreSequenceEqual([int.MinValue], values);
    }
}
