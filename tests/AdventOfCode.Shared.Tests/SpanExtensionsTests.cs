// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;

[TestClass]
public sealed class SpanExtensionsTests
{
    [TestMethod]
    [DataRow("ab\ncd")]
    [DataRow("ab\r\ncd")]
    [DataRow("ab\rcd")]
    public void GetWidthAndHeightFlattensRectangularGrids(string input)
    {
        var buffer = input.AsSpan().GetWidthAndHeight(out var width, out var height);
        var grid = input.AsSpan().AsSpan2D();

        Assert.AreEqual(2, width);
        Assert.AreEqual(2, height);
        Assert.AreEqual("abcd", buffer.ToString());
        Assert.AreEqual('c', grid[1, 0]);
    }

    [TestMethod]
    public void GetWidthAndHeightHandlesEmptyInputAndRejectsRaggedRows()
    {
        var buffer = ReadOnlySpan<char>.Empty.GetWidthAndHeight(out var width, out var height);

        Assert.AreEqual(0, buffer.Length);
        Assert.AreEqual(0, width);
        Assert.AreEqual(0, height);
        Assert.ThrowsExactly<ArgumentException>(static () => "ab\nc".AsSpan().GetWidthAndHeight(out _, out _));
        Assert.ThrowsExactly<ArgumentException>(static () => "a\nbc".AsSpan().GetWidthAndHeight(out _, out _));
    }

    [TestMethod]
    public void VerticalSplitPreservesRowsAndPreviouslyReturnedBuffers()
    {
        var enumerator = "ab cd\nef gh".VerticalSplit(' ');
        Assert.IsTrue(enumerator.MoveNext());
        var first = enumerator.Current;
        Assert.IsTrue(enumerator.MoveNext());

        Assert.AreEqual($"ab{Environment.NewLine}ef", first.ToString());
        Assert.AreEqual($"cd{Environment.NewLine}gh", enumerator.Current.ToString());
        Assert.IsFalse(enumerator.MoveNext());
        enumerator.Reset();
        Assert.IsTrue(enumerator.MoveNext());
        Assert.AreEqual(first.ToString(), enumerator.Current.ToString());
    }
}
