// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public static class MathUtils
{
    /// <summary>Returns the octal digits of a nonnegative integer as a decimal integer.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The input is negative.</exception>
    /// <exception cref="OverflowException">The octal digits do not fit in the number type.</exception>
    public static TNumber ToOctalDigits<TNumber>(TNumber value) where TNumber : struct, IBinaryInteger<TNumber>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value, nameof(value));

        var eight = TNumber.CreateChecked(8);
        var ten = TNumber.CreateChecked(10);
        var result = TNumber.Zero;
        var place = TNumber.One;

        while (value > TNumber.Zero)
        {
            var (quotient, digit) = TNumber.DivRem(value, eight);
            value = quotient;
            result = checked(result + (digit * place));

            if (value > TNumber.Zero)
            {
                place = checked(place * ten);
            }
        }

        return result;
    }

    /// <summary>
    /// Returns the greatest common divisor of two numbers.
    /// </summary>
    /// <typeparam name="TNumber">The number type to use.</typeparam>
    /// <param name="a">The first number.</param>
    /// <param name="b">The second number.</param>
    /// <returns>The nonnegative greatest common divisor, or zero when both inputs are zero.</returns>
    /// <exception cref="OverflowException">The positive divisor does not fit in the number type.</exception>
    public static TNumber Gcd<TNumber>(TNumber a, TNumber b) where TNumber : struct, INumber<TNumber>
    {
        if (!TNumber.IsFinite(a))
        {
            throw new ArgumentOutOfRangeException(nameof(a), "The number must be finite.");
        }

        if (!TNumber.IsFinite(b))
        {
            throw new ArgumentOutOfRangeException(nameof(b), "The number must be finite.");
        }

        while (b != TNumber.Zero)
        {
            if (TNumber.IsInteger(a) && (b == TNumber.One || (TNumber.IsNegative(b) && b == -TNumber.One)))
            {
                return TNumber.One;
            }

            (a, b) = (b, a % b);
        }

        return TNumber.Abs(a);
    }

    /// <summary>
    /// Returns the least common multiple of two numbers.
    /// </summary>
    /// <typeparam name="TNumber">The number type to use.</typeparam>
    /// <param name="a">The first number.</param>
    /// <param name="b">The second number.</param>
    /// <returns>The nonnegative least common multiple, or zero when either input is zero.</returns>
    /// <exception cref="OverflowException">The result does not fit in the number type.</exception>
    public static TNumber Lcm<TNumber>(TNumber a, TNumber b) where TNumber : struct, INumber<TNumber>
        => a == TNumber.Zero || b == TNumber.Zero
            ? TNumber.Zero
            : TNumber.Abs(checked((a / Gcd(a, b)) * b));

    /// <summary>
    /// Returns the least common multiple of a collection of numbers.
    /// </summary>
    /// <typeparam name="TNumber">The number type to use.</typeparam>
    /// <param name="numbers">The collection of numbers.</param>
    /// <returns>The least common multiple.</returns>
    public static TNumber Lcm<TNumber>(IEnumerable<TNumber> numbers) where TNumber : struct, INumber<TNumber>
        => TNumber.Abs(numbers.Aggregate(Lcm));

    /// <summary>
    /// Fast concatenation of two numbers.
    /// </summary>
    /// <remarks>
    /// Adapted from <see href="https://stackoverflow.com/a/26853517/4498839"/>
    /// </remarks>
    /// <param name="a">The first number.</param>
    /// <param name="b">The second number.</param>
    /// <returns>The concatenated number.</returns>
    public static ulong FastConcat(ulong a, ulong b)
    {
        if (a == 0)
        {
            return b;
        }

        checked
        {
            return b switch
            {
                < 10UL => (10UL * a) + b,
                < 100UL => (100UL * a) + b,
                < 1000UL => (1000UL * a) + b,
                < 10000UL => (10000UL * a) + b,
                < 100000UL => (100000UL * a) + b,
                < 1000000UL => (1000000UL * a) + b,
                < 10000000UL => (10000000UL * a) + b,
                < 100000000UL => (100000000UL * a) + b,
                < 1000000000UL => (1000000000UL * a) + b,
                < 10000000000UL => (10000000000UL * a) + b,
                < 100000000000UL => (100000000000UL * a) + b,
                < 1000000000000UL => (1000000000000UL * a) + b,
                < 10000000000000UL => (10000000000000UL * a) + b,
                < 100000000000000UL => (100000000000000UL * a) + b,
                < 1000000000000000UL => (1000000000000000UL * a) + b,
                < 10000000000000000UL => (10000000000000000UL * a) + b,
                < 100000000000000000UL => (100000000000000000UL * a) + b,
                < 1000000000000000000UL => (1000000000000000000UL * a) + b,
                < 10000000000000000000UL => (10000000000000000000UL * a) + b,
                _ => throw new OverflowException("The concatenated number does not fit in UInt64."),
            };
        }
    }

    /// <summary>
    /// Concatenates two finite, nonnegative whole numbers.
    /// </summary>
    /// <param name="a">The first number.</param>
    /// <param name="b">The second number.</param>
    /// <returns>The concatenated number.</returns>
    public static double FastConcat(double a, double b)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(a, nameof(a));
        ArgumentOutOfRangeException.ThrowIfNegative(b, nameof(b));
        if (!double.IsFinite(a) || a != Math.Truncate(a))
        {
            throw new ArgumentOutOfRangeException(nameof(a), "The number must be finite and whole.");
        }

        if (!double.IsFinite(b) || b != Math.Truncate(b))
        {
            throw new ArgumentOutOfRangeException(nameof(b), "The number must be finite and whole.");
        }

        if (a == 0)
        {
            return b;
        }

        var multiplier = 10d;
        while (multiplier <= b)
        {
            multiplier *= 10;
        }

        var result = (a * multiplier) + b;
        return double.IsFinite(result)
            ? result
            : throw new OverflowException("The concatenated number does not fit in Double.");
    }

    /// <summary>Enumerates subsets of <paramref name="k"/> indexes from zero through <paramref name="n"/> minus one.</summary>
    public static IEnumerable<List<int>> GetSubsetsOfSize(int n, int k)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n, nameof(n));
        ArgumentOutOfRangeException.ThrowIfNegative(k, nameof(k));
        if (k > n)
        {
            yield break;
        }

        if (k == 0)
        {
            yield return [];
            yield break;
        }

        var indices = new int[k];
        for (var i = 0; i < k; i++)
        {
            indices[i] = i;
        }

        while (true)
        {
            yield return [.. indices];

            var i = k - 1;
            while (i >= 0 && indices[i] == n - k + i)
            {
                i--;
            }

            if (i < 0)
            {
                break;
            }

            indices[i]++;
            for (var j = i + 1; j < k; j++)
            {
                indices[j] = indices[j - 1] + 1;
            }
        }
    }
}
