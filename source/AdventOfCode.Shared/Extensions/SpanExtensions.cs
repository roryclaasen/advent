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

        return new IntVector2(GetNumber<int>(span[x]), GetNumber<int>(span[y]));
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

        return new Vector2(GetNumber<float>(span[x]), GetNumber<float>(span[y]));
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

        return new Vector3(GetNumber<float>(span[x]), GetNumber<float>(span[y]), GetNumber<float>(span[z]));
    }

    /// <summary>Copies a rectangular text grid into an owned buffer without line endings.</summary>
    /// <exception cref="ArgumentException">The rows have different lengths.</exception>
    public static ReadOnlySpan<char> GetWidthAndHeight(this ReadOnlySpan<char> span, out int width, out int height)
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

        var buffer = new char[checked(width * height)];
        var offset = 0;
        foreach (var line in span.EnumerateLines())
        {
            line.CopyTo(buffer.AsSpan(offset, width));
            offset += width;
        }

        return buffer;
    }

    public static ReadOnlySpan2D<char> AsSpan2D(this ReadOnlySpan<char> span)
        => span.GetWidthAndHeight(out var width, out var height).AsSpan2D(height, width);

    public static VerticalSplitEnumerator VerticalSplit(this string str, char separator)
        => new(str.AsSpan2D(), separator);

    public static VerticalSplitEnumerator VerticalSplit(this ReadOnlySpan<char> span, char separator)
        => new(span.AsSpan2D(), separator);

    public static VerticalSplitEnumerator VerticalSplit(this ReadOnlySpan2D<char> span, char separator)
        => new(span, separator);

    private static TNumber GetNumber<TNumber>(ReadOnlySpan<char> span) where TNumber : struct, INumber<TNumber>
        => TNumber.TryParse(span, CultureInfo.InvariantCulture, out var result)
        ? result
        : throw new FormatException("Invalid number format.");
}
