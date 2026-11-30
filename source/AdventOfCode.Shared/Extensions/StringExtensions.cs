// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static partial class StringExtensions
{
    [GeneratedRegex(@"^\s*\|")]
    private static partial Regex MarginRegex { get; }

    /// <summary>
    /// Splits a string into n number of parts.
    /// <see href="https://stackoverflow.com/a/4133475/4498839"/>
    /// </summary>
    /// <param name="str">The string to split.</param>
    /// <param name="partLength">The length of each part.</param>
    /// <param name="skip">The number of chars to skip before the next part.</param>
    /// <returns><see cref="IEnumerable{string}"/> of parts.</returns>
    public static IEnumerable<string> SplitInParts(this string str, int partLength, int skip = 0)
    {
        ArgumentNullException.ThrowIfNull(str, nameof(str));

        if (partLength <= 0)
        {
            throw new ArgumentException("Part length has to be positive.", nameof(partLength));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(skip, nameof(skip));

        var step = (long)partLength + skip;
        for (long i = 0; i < str.Length; i += step)
        {
            yield return str.Substring((int)i, Math.Min(partLength, str.Length - (int)i));
        }
    }

    public static string StripMargin(this string str, string margin = "|")
    {
        ArgumentNullException.ThrowIfNull(str, nameof(str));
        ArgumentNullException.ThrowIfNull(margin, nameof(margin));

        if (margin == "|")
        {
            return string.Join(Environment.NewLine, str.Lines().Select(line => MarginRegex.Replace(line, string.Empty)));
        }

        var pattern = @"^\s*" + Regex.Escape(margin);
        return string.Join(Environment.NewLine, str.Lines().Select(line => Regex.Replace(line, pattern, string.Empty)));
    }

    public static string Indent(this string str, int length, bool firstLine = false)
    {
        ArgumentNullException.ThrowIfNull(str, nameof(str));

        var indent = new string(' ', length);
        var res = string.Join(Environment.NewLine + indent, str.Lines().Select(static line => MarginRegex.Replace(line, string.Empty)));
        return firstLine ? indent + res : res;
    }

    /// <summary>
    /// Splits a string into lines, recognizing the line endings supported by <see cref="string.ReplaceLineEndings()"/>.
    /// </summary>
    /// <param name="str">The input string</param>
    /// <param name="options">A bitwise combination of the enumeration values that specifies whether to trim substrings and include empty substrings.</param>
    /// <returns>An array whose elements contain the substrings from this instance that are delimited by <see cref="Environment.NewLine"/>.</returns>
    public static string[] Lines(this string str, StringSplitOptions options = StringSplitOptions.None) => str.Lines(1, options);

    /// <summary>
    /// Splits a string into substrings after normalizing line endings to <see cref="Environment.NewLine"/>, repeated <paramref name="count"/> times.
    /// </summary>
    /// <param name="str">The input string</param>
    /// <param name="count">The number of times to concatenate <see cref="Environment.NewLine"/>.</param>
    /// <param name="options">A bitwise combination of the enumeration values that specifies whether to trim substrings and include empty substrings.</param>
    /// <returns>An array whose elements contain the substrings from this instance that are delimited by <see cref="Environment.NewLine"/>.</returns>
    public static string[] Lines(this string str, int count, StringSplitOptions options = StringSplitOptions.None)
    {
        ArgumentNullException.ThrowIfNull(str, nameof(str));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count, nameof(count));

        if (count == 1)
        {
            return str.ReplaceLineEndings("\n").Split('\n', options);
        }

        var separator = string.Concat(Enumerable.Repeat(Environment.NewLine, count));
        return str.ReplaceLineEndings(Environment.NewLine).Split(separator, options);
    }

    /// <summary>
    /// Splits a string into substrings using a delimiter of <paramref name="count"/> consecutive spaces.
    /// </summary>
    /// <param name="str">The input string</param>
    /// <param name="count">The number of times to concatenate a space.</param>
    /// <param name="options">A bitwise combination of the enumeration values that specifies whether to trim substrings and include empty substrings.</param>
    /// <returns>An array whose elements contain the substrings from this instance that are delimited by a space.</returns>
    public static string[] Spaces(this string str, int count, StringSplitOptions options = StringSplitOptions.None)
    {
        ArgumentNullException.ThrowIfNull(str, nameof(str));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count, nameof(count));

        if (count == 1)
        {
            return str.Split(' ', options);
        }

        return str.Split(new string(' ', count), options);
    }

    /// <summary>
    /// Splits a string into substrings based on a space delimiter.
    /// </summary>
    /// <param name="str">The input string</param>
    /// <param name="options">A bitwise combination of the enumeration values that specifies whether to trim substrings and include empty substrings.</param>
    /// <returns>An array whose elements contain the substrings from this instance that are delimited by a space.</returns>
    public static string[] Spaces(this string str, StringSplitOptions options = StringSplitOptions.None) => str.Spaces(1, options);

    /// <summary>
    /// Reports the zero-based indexes of non-overlapping occurrences of a specified string within this instance.
    /// </summary>
    /// <param name="str">The input string</param>
    /// <param name="value">The string to seek.</param>
    /// <returns>The indexes of matching occurrences, or an empty sequence if no matches are found.</returns>
    public static IEnumerable<int> AllIndexesOf(this string str, string value)
    {
        ArgumentNullException.ThrowIfNull(str, nameof(str));
        ArgumentException.ThrowIfNullOrEmpty(value, nameof(value));

        var minIndex = str.IndexOf(value, StringComparison.Ordinal);
        while (minIndex != -1)
        {
            yield return minIndex;
            minIndex = str.IndexOf(value, minIndex + value.Length, StringComparison.Ordinal);
        }
    }

    /// <summary>
    /// Reports the zero-based indexes of all occurrences of a specified character within this instance.
    /// </summary>
    /// <param name="str">The input string</param>
    /// <param name="value">The string to seek.</param>
    /// <returns>The indexes of matching occurrences, or an empty sequence if no matches are found.</returns>
    public static IEnumerable<int> AllIndexesOf(this string str, char value)
    {
        ArgumentNullException.ThrowIfNull(str, nameof(str));

        var minIndex = str.IndexOf(value, StringComparison.Ordinal);
        while (minIndex != -1)
        {
            yield return minIndex;
            minIndex = str.IndexOf(value, minIndex + 1);
        }
    }
}
