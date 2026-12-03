// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class MatrixExtensions
{
    public static T[,] ToMatrix<T>(this T[][] source)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));

        var width = source.Length == 0 ? 0 : source[0].Length;
        var matrix = new T[source.Length, width];

        for (var y = 0; y < source.Length; y++)
        {
            if (source[y].Length != width)
            {
                throw new ArgumentException("All rows must have the same length.", nameof(source));
            }

            for (var x = 0; x < source[y].Length; x++)
            {
                matrix[y, x] = source[y][x];
            }
        }

        return matrix;
    }

    public static int[,] ToMatrixInt(this IEnumerable<string> source)
        => ToMatrix(source, static c => c - '0');

    public static bool[,] ToMatrixBool(this IEnumerable<string> source, char trueChar = '#')
        => ToMatrix(source, c => c == trueChar);

    public static char[,] ToMatrix(this IEnumerable<string> source)
        => ToMatrix(source, static c => c);

    public static T[,] ToMatrix<T>(this IEnumerable<string> source, Converter<char, T> charTransform)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));
        ArgumentNullException.ThrowIfNull(charTransform, nameof(charTransform));

        var sourceArray = source as string[] ?? [.. source];

        var height = sourceArray.Length;
        var width = height == 0 ? 0 : sourceArray[0].Length;

        var matrix = new T[height, width];
        for (var y = 0; y < height; y++)
        {
            if (sourceArray[y].Length != width)
            {
                throw new ArgumentException("All rows must have the same length.", nameof(source));
            }

            for (var x = 0; x < width; x++)
            {
                matrix[y, x] = charTransform.Invoke(sourceArray[y][x]);
            }
        }

        return matrix;
    }

    public static T[] GetRow<T>(this T[,] source, int rowIndex)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));

        ArgumentOutOfRangeException.ThrowIfNegative(rowIndex, nameof(rowIndex));
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(rowIndex, source.GetLength(0), nameof(rowIndex));

        var row = new T[source.GetLength(1)];
        for (var x = 0; x < row.Length; x++)
        {
            row[x] = source[rowIndex, x];
        }

        return row;
    }

    public static T[] GetColumn<T>(this T[,] source, int columnIndex)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));

        ArgumentOutOfRangeException.ThrowIfNegative(columnIndex, nameof(columnIndex));
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(columnIndex, source.GetLength(1), nameof(columnIndex));

        var column = new T[source.GetLength(0)];
        for (var y = 0; y < column.Length; y++)
        {
            column[y] = source[y, columnIndex];
        }

        return column;
    }

    public static T[,] Rotate<T>(this T[,] source, bool clockwise = true)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));

        var width = source.GetLength(0);
        var height = source.GetLength(1);

        var result = new T[height, width];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                result[y, x] = clockwise
                    ? source[width - x - 1, y]
                    : source[x, height - y - 1];
            }
        }

        return result;
    }

    public static T[,] Flip<T>(this T[,] source, bool horizontal = true)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));

        var height = source.GetLength(0);
        var width = source.GetLength(1);

        var result = new T[height, width];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                result[y, x] = horizontal
                    ? source[y, width - x - 1]
                    : source[height - y - 1, x];
            }
        }

        return result;
    }

    public static string Render(this bool[,] source, char trueChar = '#', char falseChar = ' ')
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));

        var sb = new StringBuilder();
        var lastY = source.GetLength(0) - 1;
        for (var y = 0; y < source.GetLength(0); y++)
        {
            for (var x = 0; x < source.GetLength(1); x++)
            {
                sb.Append(source[y, x] ? trueChar : falseChar);
            }

            if (y < lastY)
            {
                sb.AppendLine();
            }
        }

        return sb.ToString();
    }

    public static int Count<T>(this T[,] source, Predicate<T>? predict = null)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));

        if (predict is null)
        {
            return source.Length;
        }

        var count = 0;
        foreach (var item in source)
        {
            if (predict(item))
            {
                count++;
            }
        }

        return count;
    }

    public static int Count<T>(this T[,] source, Func<T, Vector2, bool> predict)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));
        ArgumentNullException.ThrowIfNull(predict, nameof(predict));

        var count = 0;
        for (var y = 0; y < source.GetLength(0); y++)
        {
            for (var x = 0; x < source.GetLength(1); x++)
            {
                if (predict(source[y, x], new Vector2(x, y)))
                {
                    count++;
                }
            }
        }

        return count;
    }

    public static List<(int X, int Y)> FindAll(this bool[,] source) => source.FindAll(static v => v);

    public static List<(int X, int Y)> FindAll<T>(this T[,] source, Predicate<T> predict)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));
        ArgumentNullException.ThrowIfNull(predict, nameof(predict));

        var results = new List<(int X, int Y)>();
        var height = source.GetLength(0);
        var width = source.GetLength(1);
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (predict.Invoke(source[y, x]))
                {
                    results.Add((x, y));
                }
            }
        }

        return results;
    }
}
