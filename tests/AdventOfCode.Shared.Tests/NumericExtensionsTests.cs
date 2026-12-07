// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;
using System.Linq;
using System.Numerics;

[TestClass]
public sealed class NumericExtensionsTests
{
    [TestMethod]
    [DataRow(0L, 1)]
    [DataRow(9L, 1)]
    [DataRow(10L, 2)]
    [DataRow(-123L, 3)]
    [DataRow(999999999999999999L, 18)]
    [DataRow(long.MinValue, 19)]
    [DataRow(long.MaxValue, 19)]
    public void CountDigitsCountsExactlyWithoutIncludingTheSign(long value, int expected)
    {
        Assert.AreEqual(expected, value.CountDigits());
    }

    [TestMethod]
    public void DigitsSupportUnsignedAndArbitraryPrecisionIntegers()
    {
        Assert.AreEqual(20, ulong.MaxValue.CountDigits());
        Assert.AreEqual(101, BigInteger.Pow(10, 100).CountDigits());
        Assert.AreEqual(((byte)0, byte.MaxValue), byte.MaxValue.SplitDigits(3));
        Assert.AreEqual((0UL, ulong.MaxValue), ulong.MaxValue.SplitDigits(20));
    }

    [TestMethod]
    public void SplitDigitsPreservesPartsAndHandlesTheEntireNumber()
    {
        Assert.AreEqual((12, 34), 1234.SplitDigits(2));
        Assert.AreEqual((-12, -34), (-1234).SplitDigits(2));
        Assert.AreEqual((1234, 0), 1234.SplitDigits(0));
        Assert.AreEqual((0L, long.MinValue), long.MinValue.SplitDigits(19));
        Assert.AreEqual((0, 0), 0.SplitDigits(1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => 123.SplitDigits(-1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => 123.SplitDigits(4));
    }

    [TestMethod]
    public void SplitDigitsHandlesTypeBoundariesAndRejectsOversizedSplits()
    {
        Assert.AreEqual(((byte)2, (byte)55), byte.MaxValue.SplitDigits(2));
        Assert.AreEqual((-9L, -223372036854775808L), long.MinValue.SplitDigits(18));
        Assert.AreEqual((1UL, 8446744073709551615UL), ulong.MaxValue.SplitDigits(19));
        Assert.AreEqual((long.MinValue, 0L), long.MinValue.SplitDigits(0));
        Assert.AreEqual((0, 0), 0.SplitDigits(0));

        var power = BigInteger.Pow(10, 100);
        Assert.AreEqual((new BigInteger(10), new BigInteger(123)), (power + 123).SplitDigits(99));
        Assert.AreEqual((BigInteger.Zero, -power), (-power).SplitDigits(101));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => 0.SplitDigits(2));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => byte.MaxValue.SplitDigits(4));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => long.MinValue.SplitDigits(20));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => (-123).SplitDigits(int.MaxValue));
    }

    [TestMethod]
    public void GetFactorsReturnsUniquePairsIncludingPerfectSquares()
    {
        Assert.AreSequenceEqual([1, 36, 2, 18, 3, 12, 4, 9, 6], 36.GetFactors());
        Assert.AreSequenceEqual([1U, 36U, 2U, 18U, 3U, 12U, 4U, 9U, 6U], 36U.GetFactors());
        Assert.AreSequenceEqual([1, 13], 13.GetFactors());
        Assert.AreSequenceEqual([1], 1.GetFactors());
        Assert.IsEmpty(0.GetFactors().ToArray());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => (-1).GetFactors().ToArray());
    }

    [TestMethod]
    public void GetFactorsSupportsSmallWideAndArbitraryPrecisionIntegers()
    {
        Assert.AreSequenceEqual<byte>([1, 255, 3, 85, 5, 51, 15, 17], byte.MaxValue.GetFactors());
        Assert.AreSequenceEqual<long>([1, 36, 2, 18, 3, 12, 4, 9, 6], 36L.GetFactors());
        Assert.AreSequenceEqual<UInt128>([1, 36, 2, 18, 3, 12, 4, 9, 6], ((UInt128)36).GetFactors());
        Assert.AreSequenceEqual<BigInteger>([1, 36, 2, 18, 3, 12, 4, 9, 6], new BigInteger(36).GetFactors());
        Assert.AreSequenceEqual<ulong>([1, ulong.MaxValue], ulong.MaxValue.GetFactors().Take(2));
        Assert.IsEmpty(BigInteger.Zero.GetFactors().ToArray());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => long.MinValue.GetFactors().ToArray());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => BigInteger.MinusOne.GetFactors().ToArray());
    }

    [TestMethod]
    public void GetFactorSumsMatchesTheFirstNineHouses()
    {
        Assert.AreSequenceEqual([0, 1, 3, 4, 7, 6, 12, 8, 15, 13], 9.GetFactorSums());
    }

    [TestMethod]
    public void GetFactorSumsSupportsSmallWideAndArbitraryPrecisionIntegers()
    {
        Assert.AreSequenceEqual<byte>([0, 1, 3, 4, 7, 6, 12, 8, 15, 13], ((byte)9).GetFactorSums());
        Assert.AreSequenceEqual<uint>([0, 1, 3, 4, 7, 6, 12, 8, 15, 13], 9U.GetFactorSums());
        Assert.AreSequenceEqual<long>([0, 1, 3, 4, 7, 6, 12, 8, 15, 13], 9L.GetFactorSums());
        Assert.AreSequenceEqual<UInt128>([0, 1, 3, 4, 7, 6, 12, 8, 15, 13], ((UInt128)9).GetFactorSums());
        Assert.AreSequenceEqual<BigInteger>([0, 1, 3, 4, 7, 6, 12, 8, 15, 13], new BigInteger(9).GetFactorSums());
    }

    [TestMethod]
    public void GetFactorSumsRejectsSumsThatOverflowTheNumberType()
    {
        Assert.ThrowsExactly<OverflowException>(static () => ((byte)130).GetFactorSums());
    }

    [TestMethod]
    [DataRow(9, 1)]
    [DataRow(9, 2)]
    [DataRow(9, 3)]
    [DataRow(130, 50)]
    public void GetFactorSumsHonorsTheInclusiveMultipleLimit(int maximum, int maximumMultiple)
    {
        var sums = maximum.GetFactorSums(maximumMultiple);
        for (var number = 1; number <= maximum; number++)
        {
            var expected = number.GetFactors().Where(factor => number / factor <= maximumMultiple).Sum();
            Assert.AreEqual(expected, sums[number], $"Factor sum for {number}");
        }

        Assert.AreSequenceEqual(sums.Select(static sum => new BigInteger(sum)), new BigInteger(maximum).GetFactorSums(maximumMultiple));
    }
}
