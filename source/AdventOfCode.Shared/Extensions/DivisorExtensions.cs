// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Numerics;

public static class DivisorExtensions
{
    /// <summary>
    /// Computes factor sums for every number from zero through <paramref name="number"/>.
    /// Includes a factor only when number / factor is at most <paramref name="maximumMultiple"/>.
    /// The entry for zero is zero.
    /// </summary>
    /// <remarks>The maximum must fit an array index. Factor sums use checked arithmetic.</remarks>
    public static TNumber[] GetFactorSums<TNumber>(this TNumber number, int maximumMultiple = int.MaxValue)
        where TNumber : struct, IBinaryInteger<TNumber>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(number);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximumMultiple);

        var limit = int.CreateChecked(number);
        var sums = new TNumber[limit + 1];
        for (var factor = 1; factor <= limit; factor++)
        {
            var value = TNumber.CreateChecked(factor);
            var multiples = Math.Min(limit / factor, maximumMultiple);
            for (var multiple = 1; multiple <= multiples; multiple++)
            {
                sums[factor * multiple] = checked(sums[factor * multiple] + value);
            }
        }

        return sums;
    }

    /// <summary>Enumerates positive factors in pairs, yielding square roots once. Zero has no results.</summary>
    public static IEnumerable<TNumber> GetFactors<TNumber>(this TNumber number)
        where TNumber : struct, IBinaryInteger<TNumber>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(number, nameof(number));

        for (var factor = TNumber.One; factor <= number / factor; ++factor)
        {
            if (number % factor == TNumber.Zero)
            {
                yield return factor;
                var otherFactor = number / factor;
                if (factor != otherFactor)
                {
                    yield return otherFactor;
                }
            }
        }
    }
}
