// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Numerics;

public static class DigitExtensions
{
    /// <summary>Counts decimal digits, excluding the sign. Zero has one digit.</summary>
    public static int CountDigits<TNumber>(this TNumber self) where TNumber : struct, IBinaryInteger<TNumber>
    {
        var ten = TNumber.CreateChecked(10);
        var digits = 0;
        do
        {
            digits++;
            self /= ten;
        } while (self != TNumber.Zero);

        return digits;
    }

    /// <summary>Splits off the requested number of rightmost decimal digits, preserving the sign of each part.</summary>
    public static (TNumber Left, TNumber Right) SplitDigits<TNumber>(this TNumber self, int length) where TNumber : struct, IBinaryInteger<TNumber>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length, nameof(length));

        var digits = self.CountDigits();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(length, digits, nameof(length));

        if (length == digits)
        {
            return (TNumber.Zero, self);
        }

        var ten = TNumber.CreateChecked(10);
        var divisor = TNumber.One;
        for (var i = 0; i < length; i++)
        {
            divisor = checked(divisor * ten);
        }

        var left = self / divisor;
        var right = self % divisor;
        return (left, right);
    }
}
