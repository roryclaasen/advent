// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026.Tests;

using AdventOfCode.Shared;
using AdventOfCode.Shared.Tests;

[TestClass]
public class Day6SolutionTests : SolverBaseTests<Day6Solution>
{
    [TestMethod]
    [DataRow(@"7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3", "6")]
    public void SolvePart1(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartOne(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }

    [TestMethod]
    [DataRow(@"7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3", "12,22")]
    public void SolvePart2(string input, string answer)
    {
        this.Solver.LightIdToFind = 7;
        this.Solver.Light1Position = new(11, 20);
        this.Solver.Light2Position = new(10, 22);
        this.Solver.Light3Position = new(12, 20);

        var solvedAnswer = this.Solver.PartTwo(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }
}
