// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2017.Tests;

using AdventOfCode.Shared;
using AdventOfCode.Shared.Tests;

[TestClass]
public class Day4SolutionTests : SolverBaseTests<Day4Solution>
{
    [TestMethod]
    [DataRow("aa bb cc dd ee", "1")]
    [DataRow("aa bb cc dd aa", "0")]
    [DataRow("aa bb cc dd aaa", "1")]
    public void SolvePart1(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartOne(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }

    [TestMethod]
    [DataRow("abcde fghij", "1")]
    [DataRow("abcde xyz ecdab", "0")]
    [DataRow("a ab abc abd abf abj", "1")]
    [DataRow("iiii oiii ooii oooi oooo", "1")]
    [DataRow("oiii ioii iioi iiio", "0")]
    public void SolvePart2(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartTwo(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }
}
