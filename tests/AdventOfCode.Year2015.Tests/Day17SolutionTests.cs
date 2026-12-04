// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015.Tests;

using AdventOfCode.Shared;
using AdventOfCode.Shared.Tests;

[TestClass]
public class Day17SolutionTests : SolverBaseTests<Day17Solution>
{
    [TestInitialize]
    public override void Initialize()
    {
        base.Initialize();
        this.Solver.MaxLiters = 25;
    }

    [TestMethod]
    [DataRow("25", "1")]
    [DataRow("25\n25", "2")]
    [DataRow(@"20
15
10
5
5", "4")]

    public void SolvePart1(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartOne(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }

    [TestMethod]
    [DataRow("25\n25", "1")]
    [DataRow(@"20
15
10
5
5", "2")]
    public void SolvePart2(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartTwo(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }
}
