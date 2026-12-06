// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;
using System.Linq;

[TestClass]
public sealed class MatrixExtensionsTests
{
    [TestMethod]
    public void FlipPreservesRectangularDimensionsAndReversesTheRequestedAxis()
    {
        int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 } };
        var horizontal = matrix.Flip();
        var vertical = matrix.Flip(horizontal: false);

        Assert.AreEqual(2, horizontal.GetLength(0));
        Assert.AreEqual(3, horizontal.GetLength(1));
        Assert.AreSequenceEqual([3, 2, 1, 6, 5, 4], horizontal.Cast<int>());
        Assert.AreSequenceEqual([4, 5, 6, 1, 2, 3], vertical.Cast<int>());
        Assert.AreSequenceEqual(matrix.Cast<int>(), horizontal.Flip().Cast<int>());
        Assert.AreSequenceEqual([2, 1], new int[,] { { 1 }, { 2 } }.Flip(horizontal: false).Cast<int>());
    }

    [TestMethod]
    public void ToMatrixHandlesEmptyInputsAndRejectsRaggedRows()
    {
        string[] rectangular = ["12", "34"];
        string[] shorterRow = ["12", "3"];
        string[] longerRow = ["1", "23"];
        int[][] ragged = [[1], [2, 3]];
        Assert.IsEmpty(Array.Empty<int[]>().ToMatrix());
        Assert.IsEmpty(Array.Empty<string>().ToMatrix());
        Assert.AreSequenceEqual([1, 2, 3, 4], rectangular.ToMatrixInt().Cast<int>());
        Assert.ThrowsExactly<ArgumentException>(() => shorterRow.ToMatrix());
        Assert.ThrowsExactly<ArgumentException>(() => longerRow.ToMatrix());
        Assert.ThrowsExactly<ArgumentException>(() => ragged.ToMatrix());
    }

    [TestMethod]
    public void RowsColumnsAndCountsPreserveMatrixValues()
    {
        int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 } };

        Assert.AreSequenceEqual([4, 5, 6], matrix.GetRow(1));
        Assert.AreSequenceEqual([2, 5], matrix.GetColumn(1));
        Assert.AreEqual(6, matrix.Count());
        Assert.AreEqual(3, matrix.Count(value => value % 2 == 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrix.GetRow(2));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrix.GetColumn(-1));
    }

    [TestMethod]
    public void CountProvidesIntegerCoordinatesInXYOrder()
    {
        int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 } };

        Assert.AreEqual(2, matrix.Count((int value, IntVector2 position) => value == matrix[position.Y, position.X] && position.X == 2));
    }
}
