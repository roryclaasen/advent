// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026.Tests;

using AdventOfCode.Shared;
using AdventOfCode.Shared.Tests;

[TestClass]
public class Day8SolutionTests : SolverBaseTests<Day8Solution>
{
    [TestMethod]
    [DataRow(@"Seed: abcde
Password start: 60
Password length: 8", "dceacbed")]
    public void SolvePart1(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartOne(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }

    [TestMethod]
    [DataRow(@"Seed: abcde
Password start: 60
Password length: 8", "edebcaac")]
    public void SolvePart2(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartTwo(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }
}
