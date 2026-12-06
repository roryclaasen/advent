// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

[TestClass]
public sealed class IntVector2Tests
{
    [TestMethod]
    public void SpanConstructorCopiesCoordinatesFromTheSelectedSlice()
    {
        Span<int> values = stackalloc int[] { 99, int.MinValue, int.MaxValue, 100 };
        var vector = new IntVector2(values.Slice(1, 2));
        values[1] = 0;
        values[2] = 0;

        Assert.AreEqual(int.MinValue, vector.X);
        Assert.AreEqual(int.MaxValue, vector.Y);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(3)]
    public void SpanConstructorRejectsLengthsOtherThanTwo(int length)
    {
        var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new IntVector2(new int[length]));

        Assert.AreEqual("values", exception.ParamName);
    }

    [TestMethod]
    public void ArithmeticPreservesIntegerCoordinates()
    {
        var vector = new IntVector2(16_777_217, -7);
        Assert.AreEqual(new IntVector2(16_777_218, -7), vector + IntVector2.UnitX);
        Assert.AreEqual(new IntVector2(16_777_217, -8), vector - IntVector2.UnitY);
        Assert.AreEqual(new IntVector2(33_554_434, -14), 2 * vector);
        Assert.AreEqual(2 * vector, vector * 2);
        Assert.AreEqual(new IntVector2(33_554_434, 21), vector * new IntVector2(2, -3));
        Assert.AreEqual(new IntVector2(8_388_608, -3), vector / 2);
        Assert.AreEqual(new IntVector2(8_388_608, 2), vector / new IntVector2(2, -3));
        Assert.AreEqual(new IntVector2(-16_777_217, 7), -vector);
        Assert.AreEqual(vector, +vector);
        Assert.ThrowsExactly<DivideByZeroException>(() => vector.Divide(0));
        Assert.ThrowsExactly<OverflowException>(() => new IntVector2(int.MaxValue, 0).Add(IntVector2.UnitX));
    }

    [TestMethod]
    public void CoordinatesSupportEqualityDeconstructionAndFormatting()
    {
        IntVector2 vector = (3, -5);
        var (x, y) = vector;
        Assert.AreEqual(3, x);
        Assert.AreEqual(-5, y);
        Assert.AreEqual("<3, -5>", vector.ToString());
        Assert.IsTrue(vector == new IntVector2(3, -5));
        Assert.IsTrue(vector != new IntVector2(3, 5));
        Assert.IsTrue(vector.Equals((object)new IntVector2(3, -5)));
        Assert.IsFalse(vector.Equals(null));
        Assert.HasCount(1, new HashSet<IntVector2> { vector, new(3, -5) });
    }

    [TestMethod]
    public void FloatingPointConversionTruncatesAndRejectsInvalidCoordinates()
    {
        Assert.AreEqual(new IntVector2(3, -5), (IntVector2)new Vector2(3.9f, -5.9f));
        Assert.AreEqual(new Vector2(3, -5), (Vector2)new IntVector2(3, -5));
        Assert.ThrowsExactly<OverflowException>(() => (IntVector2)new Vector2(float.NaN, 0));
        Assert.ThrowsExactly<OverflowException>(() => (IntVector2)new Vector2(0, float.PositiveInfinity));
        Assert.ThrowsExactly<OverflowException>(() => (IntVector2)new Vector2(2_147_483_648f, 0));
    }

    [TestMethod]
    public void GridHelpersPreservePrecisionAndNeighborOrder()
    {
        var vector = new IntVector2(16_777_217, -3);
        var tuple = (vector.X, vector.Y);
        Assert.AreSequenceEqual(tuple.EightNeighbors().Select(static p => (IntVector2)p), vector.EightNeighbors());
        Assert.AreSequenceEqual(tuple.FourNeighbors().Select(static p => (IntVector2)p), vector.FourNeighbors());
        Assert.AreSequenceEqual(tuple.CornerNeighbors().Select(static p => (IntVector2)p), vector.CornerNeighbors());
        Assert.IsTrue(IntVector2.Zero.WithinBounds(2, 3));
        Assert.IsFalse(new IntVector2(2, 0).WithinBounds(2, 3));
        Assert.IsFalse(new IntVector2(0, -1).WithinBounds(2, 3));
        Assert.IsTrue(vector.WithinBounds(new IntVector2(16_777_216, -4), new IntVector2(16_777_218, -2)));
        Assert.IsTrue(new IntVector2(int.MaxValue, int.MaxValue).WithinBounds(new IntVector2(int.MaxValue, int.MaxValue), 1, 1));
        Assert.IsFalse(vector.WithinBounds(vector, 0, 1));
    }

    [TestMethod]
    [DataRow(Direction.Up, 0, -1)]
    [DataRow(Direction.Right, 1, 0)]
    [DataRow(Direction.Down, 0, 1)]
    [DataRow(Direction.Left, -1, 0)]
    public void DirectionsUseGridCoordinates(Direction direction, int x, int y)
    {
        Assert.AreEqual(new IntVector2(x, y), direction.ToIntVector());
        Assert.AreEqual(new Vector2(x, y), direction.ToVector());
    }

    [TestMethod]
    [DataRow("16777217,-7", 16_777_217, -7)]
    [DataRow(" -2, +3 ", -2, 3)]
    [DataRow("-2147483648,2147483647", int.MinValue, int.MaxValue)]
    public void ParsingPreservesIntegerCoordinates(string input, int x, int y)
        => Assert.AreEqual(new IntVector2(x, y), input.AsSpan().ToIntVector2());

    [TestMethod]
    [DataRow("")]
    [DataRow("1")]
    [DataRow("1,")]
    [DataRow("1,2,3")]
    [DataRow("1.5,2")]
    [DataRow("2147483648,0")]
    public void ParsingRejectsInvalidCoordinates(string input)
        => Assert.ThrowsExactly<FormatException>(() => input.AsSpan().ToIntVector2());
}
