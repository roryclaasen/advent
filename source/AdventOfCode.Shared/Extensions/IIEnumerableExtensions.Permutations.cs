// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Linq;

public static partial class IIEnumerableExtensions
{
    /// <summary>
    /// Finds all permutations of the given values.
    /// </summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="values">The values to permutate.</param>
    /// <param name="start">Optional starting value for all permutations</param>
    /// <param name="end">Optional ending value for all permutations</param>
    /// <returns>A list of all the possible permutations of the provided values.</returns>
    public static List<List<T>> Permutations<T>(this IEnumerable<T> values, T? start = null, T? end = null) where T : class
        => [.. values.EnumeratePermutations(start, end)];

    /// <summary>Enumerates permutations of distinct values, optionally fixing the first and last values.</summary>
    /// <returns>Independent lists in input order, generated one permutation at a time.</returns>
    /// <exception cref="ArgumentException">Values are duplicated, or a fixed endpoint is not in the input.</exception>
    public static IEnumerable<List<T>> EnumeratePermutations<T>(this IEnumerable<T> values, T? start = null, T? end = null) where T : class
    {
        ArgumentNullException.ThrowIfNull(values, nameof(values));

        var source = values.ToArray();
        if (new HashSet<T>(source).Count != source.Length)
        {
            throw new ArgumentException("Values must be distinct.", nameof(values));
        }

        var startIndex = start is null ? -1 : Array.IndexOf(source, start);
        var endIndex = end is null ? -1 : Array.IndexOf(source, end);
        if (start is not null && startIndex < 0)
        {
            throw new ArgumentException("The starting value must be in the input.", nameof(start));
        }

        if (end is not null && endIndex < 0)
        {
            throw new ArgumentException("The ending value must be in the input.", nameof(end));
        }

        var visited = new bool[source.Length];
        var permutation = new T[source.Length];
        var firstIndex = 0;
        if (startIndex >= 0)
        {
            visited[startIndex] = true;
            permutation[firstIndex++] = source[startIndex];
        }

        foreach (var result in Permute(firstIndex))
        {
            yield return result;
        }

        IEnumerable<List<T>> Permute(int index)
        {
            if (index == source.Length)
            {
                yield return [.. permutation];
                yield break;
            }

            for (var i = 0; i < source.Length; i++)
            {
                if (visited[i] || (endIndex >= 0 && (index == source.Length - 1 ? i != endIndex : i == endIndex)))
                {
                    continue;
                }

                visited[i] = true;
                permutation[index] = source[i];
                foreach (var result in Permute(index + 1))
                {
                    yield return result;
                }

                visited[i] = false;
            }
        }
    }
}
