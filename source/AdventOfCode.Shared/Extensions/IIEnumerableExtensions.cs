// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Numerics;

public static partial class IIEnumerableExtensions
{
    /// <inheritdoc cref="Product{TSource, TResult}(IEnumerable{TSource})"/>
    public static TNumber Product<TNumber>(this IEnumerable<TNumber> source)
        where TNumber : struct, INumber<TNumber>
        => Product<TNumber, TNumber>(source);

    /// <summary>Multiplies the elements of a sequence using checked arithmetic.</summary>
    /// <typeparam name="TSource">The numeric element type.</typeparam>
    /// <typeparam name="TResult">The numeric type used for conversion, accumulation, and the result.</typeparam>
    /// <param name="source">The sequence of numbers to multiply.</param>
    /// <returns>The product, or one for an empty sequence.</returns>
    public static TResult Product<TSource, TResult>(this IEnumerable<TSource> source)
        where TSource : struct, INumber<TSource>
        where TResult : struct, INumber<TResult>
    {
        ArgumentNullException.ThrowIfNull(source);

        TResult result = TResult.One;
        foreach (var item in source)
        {
            checked
            {
                result *= TResult.CreateChecked(item);
            }
        }

        return result;
    }
}
