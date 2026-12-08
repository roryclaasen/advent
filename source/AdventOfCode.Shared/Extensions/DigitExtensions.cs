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
    public static (TNumber Quotient, TNumber Remainder) SplitDigits<TNumber>(this TNumber self, int length) where TNumber : struct, IBinaryInteger<TNumber>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length, nameof(length));

        if (length == 0)
        {
            return (self, TNumber.Zero);
        }

        var ten = TNumber.CreateChecked(10);
        var divisor = TNumber.One;
        var remaining = self;
        for (var i = 0; i < length; i++)
        {
            remaining /= ten;
            if (remaining == TNumber.Zero)
            {
                ArgumentOutOfRangeException.ThrowIfGreaterThan(length, i + 1, nameof(length));
                return (TNumber.Zero, self);
            }

            divisor = checked(divisor * ten);
        }

        return (remaining, self - (remaining * divisor));
    }
}
