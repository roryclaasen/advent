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
    [DataRow("\r\n first \r\n\r\n last \r\n")]
    [DataRow("\r first \r\r last \r")]
    [DataRow("\r\n first \n\r last \r\n")]
    public void LinesRecognizesLineEndingsAndPreservesSplitOptions(string input)
    {
        string[] expectedLines = ["", " first ", "", " last ", ""];
        string[] expectedTrimmedLines = ["first", "last"];
        Assert.AreSequenceEqual(expectedLines, input.Lines());
        Assert.AreSequenceEqual(expectedTrimmedLines, input.Lines(StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }

    [TestMethod]
    [DataRow("first\nline\n\nlast")]
    [DataRow("first\r\nline\r\n\r\nlast")]
    [DataRow("first\rline\r\rlast")]
    [DataRow("first\rline\r\n\nlast")]
    public void LinesSplitsBlocksAndNormalizesContainedLineEndings(string input)
    {
        Assert.AreSequenceEqual([$"first{Environment.NewLine}line", "last"], input.Lines(2));
    }

    [TestMethod]
    public void LinesRecognizesUnicodeLineEndings()
    {
        Assert.AreSequenceEqual(["first", "second", "third", "fourth"], "first\u0085second\u2028third\u2029fourth".Lines());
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
}
