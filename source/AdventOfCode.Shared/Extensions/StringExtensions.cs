// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static partial class StringExtensions
{
    private const string UnixLineEnding = "\n";
    private const char UnixLineEndingChar = '\n';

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
    /// Splits a string into lines using LF delimiters without normalizing line endings.
    /// </summary>
    /// <param name="str">The input string</param>
    /// <param name="options">A bitwise combination of the enumeration values that specifies whether to trim substrings and include empty substrings.</param>
    /// <returns>An array whose elements contain the substrings delimited by LF characters.</returns>
    public static string[] Lines(this string str, StringSplitOptions options = StringSplitOptions.None) => str.Lines(1, options);

    /// <summary>
    /// Splits a string into substrings using consecutive LF delimiters without normalizing line endings.
    /// </summary>
    /// <param name="str">The input string</param>
    /// <param name="count">The number of consecutive LF characters in the delimiter.</param>
    /// <param name="options">A bitwise combination of the enumeration values that specifies whether to trim substrings and include empty substrings.</param>
    /// <returns>An array whose elements contain the substrings delimited by the specified number of LF characters.</returns>
    public static string[] Lines(this string str, int count, StringSplitOptions options = StringSplitOptions.None)
    {
        ArgumentNullException.ThrowIfNull(str, nameof(str));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count, nameof(count));

        if (count == 1)
        {
            return str.Split(UnixLineEndingChar, options);
        }

        return str.Split(new string(UnixLineEndingChar, count), options);
    }

    /// <summary>
    /// Replaces all line endings in the string with Unix line endings.
    /// </summary>
    /// <remarks>Throws <see cref="ArgumentNullException"/> if <paramref name="str"/> is <see langword="null"/>.</remarks>
    /// <param name="str">The string whose line endings to normalize.</param>
    /// <returns>The string with all line endings replaced by Unix line endings.</returns>
    public static string NormalizeUnixLineEndings(this string str)
    {
        ArgumentNullException.ThrowIfNull(str, nameof(str));
        return str.ReplaceLineEndings(UnixLineEnding);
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
    /// Splits a string into substrings using a delimiter of <paramref name="count"/> consecutive tabs.
    /// </summary>
    /// <param name="str">The input string</param>
    /// <param name="count">The number of times to concatenate a tab.</param>
    /// <param name="options">A bitwise combination of the enumeration values that specifies whether to trim substrings and include empty substrings.</param>
    /// <returns>An array whose elements contain the substrings from this instance that are delimited by a tab.</returns>
    public static string[] Tabs(this string str, int count, StringSplitOptions options = StringSplitOptions.None)
    {
        ArgumentNullException.ThrowIfNull(str, nameof(str));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count, nameof(count));
        if (count == 1)
        {
            return str.Split('\t', options);
        }

        return str.Split(new string('\t', count), options);
    }

    /// <summary>
    /// Splits a string into substrings based on a tab delimiter.
    /// </summary>
    /// <param name="str">The input string</param>
    /// <param name="options">A bitwise combination of the enumeration values that specifies whether to trim substrings and include empty substrings.</param>
    /// <returns>An array whose elements contain the substrings from this instance that are delimited by a tab.</returns>
    public static string[] Tabs(this string str, StringSplitOptions options = StringSplitOptions.None) => str.Tabs(1, options);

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
