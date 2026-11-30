// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;

[SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1101:Prefix local calls with this")]
public static class RangeExtensions
{
    extension(Range range)
    {
        public IEnumerable<int> ToEnumerable()
        {
            for (var value = range.Start.Value; value <= range.End.Value; value++)
            {
                yield return value;
                if (value == range.End.Value)
                {
                    yield break;
                }
            }
        }

        public RangeEnumerator<int> GetEnumerator() => new(range.Start.Value, range.End.Value);
    }

    public static Range ToRange(this IEnumerable<int> values)
    {
        ArgumentNullException.ThrowIfNull(values, nameof(values));

        using var enumerator = values.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            throw new ArgumentException("The input must contain exactly two values.", nameof(values));
        }

        var start = enumerator.Current;
        if (!enumerator.MoveNext())
        {
            throw new ArgumentException("The input must contain exactly two values.", nameof(values));
        }

        var end = enumerator.Current;
        if (enumerator.MoveNext())
        {
            throw new ArgumentException("The input must contain exactly two values.", nameof(values));
        }

        return new Range(start, end);
    }

    public static RangeEnumerator<TNumber> GetEnumerator<TNumber>(this (TNumber Start, TNumber End) range)
        where TNumber : struct, INumber<TNumber>
        => new(range.Start, range.End);

    public static RangeEnumerator<TNumber> GetEnumerator<TNumber>(this Tuple<TNumber, TNumber> range)
        where TNumber : struct, INumber<TNumber>
        => new(range.Item1, range.Item2);
}
