// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Globalization;
using System.Numerics;
using CommunityToolkit.HighPerformance;

public static class SpanExtensions
{
    public static IntVector2 ToIntVector2(this ReadOnlySpan<char> span)
    {
        var cords = span.Split(',');

        var x = cords.MoveNext() ? cords.Current : throw new FormatException($"Invalid {nameof(IntVector2)} format.");
        var y = cords.MoveNext() ? cords.Current : throw new FormatException($"Invalid {nameof(IntVector2)} format.");
        if (cords.MoveNext())
        {
            throw new FormatException($"Invalid {nameof(IntVector2)} format.");
        }

        return new IntVector2(span[x].AsNumber<int>(), span[y].AsNumber<int>());
    }

    public static Vector2 ToVector2(this ReadOnlySpan<char> span)
    {
        var cords = span.Split(',');

        var x = cords.MoveNext() ? cords.Current : throw new FormatException($"Invalid {nameof(Vector2)} format.");
        var y = cords.MoveNext() ? cords.Current : throw new FormatException($"Invalid {nameof(Vector2)} format.");
        if (cords.MoveNext())
        {
            throw new FormatException($"Invalid {nameof(Vector2)} format.");
        }

        return new Vector2(span[x].AsNumber<float>(), span[y].AsNumber<float>());
    }

    public static Vector3 ToVector3(this ReadOnlySpan<char> span)
    {
        var cords = span.Split(',');

        var x = cords.MoveNext() ? cords.Current : throw new FormatException($"Invalid {nameof(Vector3)} format.");
        var y = cords.MoveNext() ? cords.Current : throw new FormatException($"Invalid {nameof(Vector3)} format.");
        var z = cords.MoveNext() ? cords.Current : throw new FormatException($"Invalid {nameof(Vector3)} format.");
        if (cords.MoveNext())
        {
            throw new FormatException($"Invalid {nameof(Vector3)} format.");
        }

        return new Vector3(span[x].AsNumber<float>(), span[y].AsNumber<float>(), span[z].AsNumber<float>());
    }

    /// <summary>Copies a rectangular text grid into an owned buffer without line endings.</summary>
    /// <exception cref="ArgumentException">The rows have different lengths.</exception>
    public static Span<char> GetWidthAndHeight(this ReadOnlySpan<char> span, out int width, out int height)
    {
        height = 0;
        width = 0;
        if (span.IsEmpty)
        {
            return [];
        }

        foreach (var line in span.EnumerateLines())
        {
            if (height == 0)
            {
                width = line.Length;
            }
            else if (line.Length != width)
            {
                throw new ArgumentException("All rows must have the same length.", nameof(span));
            }

            height++;
        }

        var buffer = new char[width * height];
        var offset = 0;
        foreach (var line in span.EnumerateLines())
        {
            line.CopyTo(buffer.AsSpan(offset, width));
            offset += width;
        }

        return buffer;
    }

    /// <summary>Copies a rectangular text grid into a writable grid without line endings.</summary>
    /// <exception cref="ArgumentException">The rows have different lengths.</exception>
    public static Span2D<char> AsSpan2D(this ReadOnlySpan<char> span)
        => span.GetWidthAndHeight(out var width, out var height).AsSpan2D(height, width);

    /// <summary>Copies a rectangular text grid into a read-only grid without line endings.</summary>
    /// <exception cref="ArgumentException">The rows have different lengths.</exception>
    public static ReadOnlySpan2D<char> AsReadOnlySpan2D(this ReadOnlySpan<char> span)
        => span.AsSpan2D();

    public static VerticalSplitEnumerator VerticalSplit(this string str, char separator)
        => new(str.AsReadOnlySpan2D(), separator);

    public static VerticalSplitEnumerator VerticalSplit(this ReadOnlySpan<char> span, char separator)
        => new(span.AsReadOnlySpan2D(), separator);

    public static VerticalSplitEnumerator VerticalSplit(this ReadOnlySpan2D<char> span, char separator)
        => new(span, separator);

    /// <summary>Converts <paramref name="span"/> to a number of type <typeparamref name="TNumber"/>.</summary>
    public static TNumber AsNumber<TNumber>(this ReadOnlySpan<char> span) where TNumber : struct, INumber<TNumber>
        => TNumber.TryParse(span, CultureInfo.InvariantCulture, out var result)
        ? result
        : throw new FormatException("Invalid number format.");
}
