// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections;
using System.Collections.Generic;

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
        using var state = new PermutationState<T>(values, start, end);
        while (state.MoveNext())
        {
            yield return [.. state.Current];
        }
    }

    /// <summary>Invokes a callback for each permutation in input order, optionally fixing its endpoints.</summary>
    /// <param name="values">Distinct values to permute. The source is enumerated once.</param>
    /// <param name="action">Receives a read-only view of a reused buffer, valid only during the callback.</param>
    /// <param name="start">Optional starting value for all permutations.</param>
    /// <param name="end">Optional ending value for all permutations.</param>
    /// <remarks>No result list is allocated per permutation. Callback exceptions propagate to the caller.</remarks>
    /// <exception cref="ArgumentNullException">The source or callback is null.</exception>
    /// <exception cref="ArgumentException">Values are duplicated, or a fixed endpoint is not in the input.</exception>
    public static void ForEachPermutation<T>(this IEnumerable<T> values, Action<ReadOnlySpan<T>> action, T? start = null, T? end = null) where T : class
    {
        ArgumentNullException.ThrowIfNull(action, nameof(action));

        using var state = new PermutationState<T>(values, start, end);
        while (state.MoveNext())
        {
            action.Invoke(state.Current);
        }
    }

    private sealed class PermutationState<T> : IEnumerator<T[]> where T : class
    {
        private readonly int[] indices;
        private readonly int offset;
        private bool started;
        private bool completed;

        public PermutationState(IEnumerable<T> values, T? start, T? end)
        {
            ArgumentNullException.ThrowIfNull(values, nameof(values));

            var source = values as T[] ?? [.. values];
            if (new HashSet<T>(source).Count != source.Length)
            {
                throw new ArgumentException("Values must be distinct.", nameof(values));
            }

            var startIndex = start is null ? -1 : source.IndexOf(start);
            var endIndex = end is null ? -1 : source.IndexOf(end);
            if (start is not null && startIndex < 0)
            {
                throw new ArgumentException("The starting value must be in the input.", nameof(start));
            }

            if (end is not null && endIndex < 0)
            {
                throw new ArgumentException("The ending value must be in the input.", nameof(end));
            }

            this.Current = new T[source.Length];
            this.offset = startIndex >= 0 ? 1 : 0;
            var fixedEndCount = endIndex >= 0 && endIndex != startIndex ? 1 : 0;
            this.indices = new int[source.Length - this.offset - fixedEndCount];
            this.completed = source.Length > 1 && startIndex >= 0 && startIndex == endIndex;

            if (startIndex >= 0)
            {
                this.Current[0] = source[startIndex];
            }

            if (endIndex >= 0)
            {
                this.Current[^1] = source[endIndex];
            }

            var index = 0;
            for (var i = 0; i < source.Length; i++)
            {
                if (i != startIndex && i != endIndex)
                {
                    this.indices[index] = i;
                    this.Current[this.offset + index++] = source[i];
                }
            }
        }

        public T[] Current { get; }

        object IEnumerator.Current => this.Current;

        public bool MoveNext()
        {
            if (this.completed)
            {
                return false;
            }

            if (!this.started)
            {
                this.started = true;
                return true;
            }

            var pivot = this.indices.Length - 2;
            while (pivot >= 0 && this.indices[pivot] > this.indices[pivot + 1])
            {
                pivot--;
            }

            if (pivot < 0)
            {
                this.completed = true;
                return false;
            }

            var successor = this.indices.Length - 1;
            while (this.indices[successor] < this.indices[pivot])
            {
                successor--;
            }

            (this.indices[pivot], this.indices[successor]) = (this.indices[successor], this.indices[pivot]);
            (this.Current[this.offset + pivot], this.Current[this.offset + successor]) = (this.Current[this.offset + successor], this.Current[this.offset + pivot]);
            var suffixLength = this.indices.Length - pivot - 1;
            Array.Reverse(this.indices, pivot + 1, suffixLength);
            Array.Reverse(this.Current, this.offset + pivot + 1, suffixLength);
            return true;
        }

        public void Reset() => throw new NotSupportedException();

        void IDisposable.Dispose()
        {
        }
    }
}
