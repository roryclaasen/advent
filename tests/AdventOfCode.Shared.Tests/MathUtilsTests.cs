// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;
using System.Linq;
using System.Numerics;

[TestClass]
public sealed class MathUtilsTests
{
    [TestMethod]
    [DataRow(0, 0)]
    [DataRow(7, 7)]
    [DataRow(8, 10)]
    [DataRow(123, 173)]
    [DataRow(173, 255)]
    [DataRow(134217728, 1000000000)]
    public void ToOctalDigitsConvertsNumbersAndPreservesZeroDigits(int value, int expected)
    {
        Assert.AreEqual(expected, MathUtils.ToOctalDigits(value));
    }

    [TestMethod]
    public void ToOctalDigitsSupportsUnsignedAndLargeIntegerTypes()
    {
        Assert.AreEqual(173U, MathUtils.ToOctalDigits(123U));
        Assert.AreEqual(1000000000000000000L, MathUtils.ToOctalDigits(1L << 54));
        Assert.AreEqual(BigInteger.Pow(10, 30), MathUtils.ToOctalDigits(BigInteger.One << 90));
    }

    [TestMethod]
    public void ToOctalDigitsRejectsNegativeInputsAndOverflow()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => MathUtils.ToOctalDigits(-1));
        Assert.ThrowsExactly<OverflowException>(static () => MathUtils.ToOctalDigits(1 << 30));
        Assert.ThrowsExactly<OverflowException>(static () => MathUtils.ToOctalDigits(1L << 57));
    }

    [TestMethod]
    [DataRow(54, 24, 6)]
    [DataRow(-54, 24, 6)]
    [DataRow(54, -24, 6)]
    [DataRow(-54, -24, 6)]
    [DataRow(0, -24, 24)]
    [DataRow(0, 0, 0)]
    [DataRow(int.MinValue, -1, 1)]
    [DataRow(int.MinValue, 2, 2)]
    public void GcdReturnsNonnegativeDivisors(int a, int b, int expected)
    {
        Assert.AreEqual(expected, MathUtils.Gcd(a, b));
    }

    [TestMethod]
    public void GcdSupportsUnsignedAndLargeIntegers()
    {
        Assert.AreEqual(6U, MathUtils.Gcd(54U, 24U));
        var factor = BigInteger.Pow(10, 100);
        Assert.AreEqual(factor, MathUtils.Gcd(factor * 3, factor * 5));
        Assert.ThrowsExactly<OverflowException>(static () => MathUtils.Gcd(int.MinValue, 0));
    }

    [TestMethod]
    public void GcdPreservesFractionalInputsAndRejectsNonfiniteValues()
    {
        Assert.AreEqual(0.5, MathUtils.Gcd(1.5, 1));
        Assert.AreEqual(0.5, MathUtils.Gcd(1.5, -1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => MathUtils.Gcd(double.NaN, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => MathUtils.Gcd(1, double.PositiveInfinity));
    }

    [TestMethod]
    [DataRow(6, 8, 24)]
    [DataRow(-6, 8, 24)]
    [DataRow(6, -8, 24)]
    [DataRow(0, 0, 0)]
    [DataRow(0, int.MinValue, 0)]
    [DataRow(1000000000, 1000000000, 1000000000)]
    public void LcmHandlesSignsZeroAndAvoidableOverflow(int a, int b, int expected)
    {
        Assert.AreEqual(expected, MathUtils.Lcm(a, b));
    }

    [TestMethod]
    public void LcmCombinesASequenceAndRejectsUnrepresentableResults()
    {
        int[] values = [6, 8, 9];
        int[] single = [-6];
        Assert.AreEqual(72, MathUtils.Lcm(values));
        Assert.AreEqual(6, MathUtils.Lcm(single));
        Assert.ThrowsExactly<OverflowException>(static () => MathUtils.Lcm(int.MaxValue, 2));
        Assert.ThrowsExactly<InvalidOperationException>(static () => MathUtils.Lcm(Array.Empty<int>()));
    }

    [TestMethod]
    [DataRow(12UL, 34UL, 1234UL)]
    [DataRow(12UL, 0UL, 120UL)]
    [DataRow(12UL, 1000000000UL, 121000000000UL)]
    [DataRow(1UL, 8446744073709551615UL, ulong.MaxValue)]
    [DataRow(0UL, ulong.MaxValue, ulong.MaxValue)]
    public void FastConcatSupportsTheFullUnsignedRange(ulong a, ulong b, ulong expected)
    {
        Assert.AreEqual(expected, MathUtils.FastConcat(a, b));
    }

    [TestMethod]
    [DataRow(12d, 0d, 120d)]
    [DataRow(12d, 34d, 1234d)]
    [DataRow(1d, 999999999999999d, 1999999999999999d)]
    [DataRow(0d, double.MaxValue, double.MaxValue)]
    public void FastConcatHandlesZeroAndDigitBoundaries(double a, double b, double expected)
    {
        Assert.AreEqual(expected, MathUtils.FastConcat(a, b));
    }

    [TestMethod]
    public void FastConcatRejectsOverflowAndInvalidFloatingPointInputs()
    {
        Assert.ThrowsExactly<OverflowException>(static () => MathUtils.FastConcat(ulong.MaxValue, 0UL));
        Assert.ThrowsExactly<OverflowException>(static () => MathUtils.FastConcat(1UL, ulong.MaxValue));
        Assert.ThrowsExactly<OverflowException>(static () => MathUtils.FastConcat(double.MaxValue, 0d));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => MathUtils.FastConcat(1d, -1d));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => MathUtils.FastConcat(1.5d, 2d));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => MathUtils.FastConcat(1d, double.PositiveInfinity));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => MathUtils.FastConcat(double.NaN, 1d));
    }

    [TestMethod]
    public void GetSubsetsOfSizeHandlesLimitsAndReturnsIndependentResults()
    {
        var subsets = MathUtils.GetSubsetsOfSize(4, 2).ToArray();
        Assert.AreSequenceEqual(["0,1", "0,2", "0,3", "1,2", "1,3", "2,3"], subsets.Select(static s => string.Join(',', s)));
        subsets[0][0] = 99;
        Assert.AreSequenceEqual([0, 2], subsets[1]);
        Assert.IsEmpty(Assert.ContainsSingle(MathUtils.GetSubsetsOfSize(0, 0).ToArray()));
        Assert.IsEmpty(MathUtils.GetSubsetsOfSize(2, 3).ToArray());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => MathUtils.GetSubsetsOfSize(-1, 0).ToArray());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => MathUtils.GetSubsetsOfSize(2, -1).ToArray());
    }
}
