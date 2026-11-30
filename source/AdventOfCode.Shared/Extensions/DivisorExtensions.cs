// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;

public static class DivisorExtensions
{
    public static IEnumerable<uint> GetFactors(this uint number)
    {
        var max = (uint)Math.Sqrt(number);

        for (uint factor = 1; factor <= max; ++factor)
        {
            if (number % factor == 0)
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

    public static IEnumerable<int> GetFactors(this int number)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(number, nameof(number));
        var max = (int)Math.Sqrt(number);

        for (int factor = 1; factor <= max; ++factor)
        {
            if (number % factor == 0)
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
