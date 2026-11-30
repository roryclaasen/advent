// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Linq;

public static partial class IIEnumerableExtensions
{
    /// <summary>
    /// Finds all the combinations of the given values.
    /// </summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="values">The values to find combinations.</param>
    /// <param name="count">The size of each combination.</param>
    /// <returns>An enumerable containing all the subsequent combinations of the values provided.</returns>
    public static IEnumerable<T[]> Combinations<T>(this IEnumerable<T> values, int count)
    {
        ArgumentNullException.ThrowIfNull(values, nameof(values));
        ArgumentOutOfRangeException.ThrowIfNegative(count, nameof(count));

        if (count == 0)
        {
            yield return [];
            yield break;
        }

        var source = values.ToArray();
        if (count > source.Length)
        {
            yield break;
        }

        var indexes = new int[count];
        for (var i = 0; i < count; i++)
        {
            indexes[i] = i;
        }

        while (true)
        {
            var combination = new T[count];
            for (var i = 0; i < count; i++)
            {
                combination[i] = source[indexes[i]];
            }

            yield return combination;

            var position = count - 1;
            while (position >= 0 && indexes[position] == source.Length - count + position)
            {
                position--;
            }

            if (position < 0)
            {
                yield break;
            }

            indexes[position]++;
            for (var i = position + 1; i < count; i++)
            {
                indexes[i] = indexes[i - 1] + 1;
            }
        }
    }
}
