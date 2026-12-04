// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Numerics;

public static class DivisorExtensions
{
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
