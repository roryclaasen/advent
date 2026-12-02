// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026.Tests;

using AdventOfCode.Shared;
using AdventOfCode.Shared.Tests;

[TestClass]
public class Day2SolutionTests : SolverBaseTests<Day2Solution>
{
    [TestMethod]
    [DataRow("roygbv", "11")]
    [DataRow("vbgyor", "30")]
    [DataRow("vvvvvv", "35")]
    public void SolvePart1(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartOne(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }

    [TestMethod]
    [DataRow("rybryb", "32")]
    [DataRow("groovyyoyo", "55")]
    [DataRow("roygbvroygbvroygbv", "103")]
    public void SolvePart2(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartTwo(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }
}
