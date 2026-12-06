// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;
using System.Linq;

[TestClass]
public sealed class StringExtensionsTests
{
    [TestMethod]
    [DataRow("\n first \n\n last \n")]
    public void LinesSplitsOnLfAndPreservesSplitOptions(string input)
    {
        string[] expectedLines = ["", " first ", "", " last ", ""];
        string[] expectedTrimmedLines = ["first", "last"];
        Assert.AreSequenceEqual(expectedLines, input.Lines());
        Assert.AreSequenceEqual(expectedTrimmedLines, input.Lines(StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }

    [TestMethod]
    [DataRow("first\nline\n\nlast", "first\nline")]
    [DataRow("first\rline\n\nlast", "first\rline")]
    public void LinesSplitsBlocksWithoutNormalizingContainedLineEndings(string input, string firstBlock)
    {
        Assert.AreSequenceEqual([firstBlock, "last"], input.Lines(2));
    }

    [TestMethod]
    public void LinesPreservesNonLfLineEndings()
    {
        const string input = "first\rsecond\u0085third\u2028fourth\u2029fifth";
        Assert.AreSequenceEqual([input], input.Lines());
    }

    [TestMethod]
    public void SplitInPartsPreservesSkippingAndHandlesLargeSteps()
    {
        Assert.AreSequenceEqual(["abc", "def", "g"], "abc def g".SplitInParts(3, 1));
        Assert.AreSequenceEqual(["abc"], "abc".SplitInParts(int.MaxValue, int.MaxValue));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => "abc".SplitInParts(1, -1).ToArray());
    }

    [TestMethod]
    public void AllIndexesOfReturnsNonOverlappingMatchesAndRejectsEmptySearch()
    {
        Assert.AreSequenceEqual([0, 2], "aaaaa".AllIndexesOf("aa"));
        Assert.AreSequenceEqual([0, 1, 2], "aaa".AllIndexesOf('a'));
        Assert.IsEmpty("abc".AllIndexesOf("missing").ToArray());
        Assert.ThrowsExactly<ArgumentException>(static () => "abc".AllIndexesOf(string.Empty).ToArray());
    }

    [TestMethod]
    public void StripMarginSupportsDefaultAndLiteralCustomMargins()
    {
        Assert.AreEqual($"first{Environment.NewLine}second", "  |first\n|second".StripMargin());
        Assert.AreEqual($"first{Environment.NewLine}second", "  .*first\n.*second".StripMargin(".*"));
        Assert.AreEqual($"first{Environment.NewLine}  second", "|first\n|second".Indent(2));
        Assert.AreEqual($"  first{Environment.NewLine}  second", "|first\n|second".Indent(2, firstLine: true));
    }

    [TestMethod]
    public void SpacesPreservesDelimiterLengthsAndSplitOptions()
    {
        Assert.AreSequenceEqual(["a", "", "b"], "a  b".Spaces());
        Assert.AreSequenceEqual(["a", "b"], " a  b ".Spaces(StringSplitOptions.RemoveEmptyEntries));
        Assert.AreSequenceEqual(["a b", "c"], "a b  c".Spaces(2));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => "a b".Spaces(0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => "a\nb".Lines(0));
    }

    [TestMethod]
    public void TabsPreservesDelimiterLengthsAndSplitOptions()
    {
        Assert.AreSequenceEqual(["a", "", "b"], "a\t\tb".Tabs());
        Assert.AreSequenceEqual(["a", "b"], "\ta\t\tb\t".Tabs(StringSplitOptions.RemoveEmptyEntries));
        Assert.AreSequenceEqual(["a\tb", "c"], "a\tb\t\tc".Tabs(2));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => "a\tb".Tabs(0));
    }
}
