// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015.Tests;

using AdventOfCode.Shared;
using AdventOfCode.Shared.Tests;

[TestClass]
public class Day24SolutionTests : SolverBaseTests<Day24Solution>
{
    [TestMethod]
    [DataRow("1\n2\n3\n3", "3")]
    [DataRow("1\n1\n2\n2\n3\n3", "3")]
    [DataRow(@"1
2
3
4
5
7
8
9
10
11", "99")]
    public void SolvePart1(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartOne(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }

    [TestMethod]
    [DataRow("1\n2\n3\n3\n3", "3")]
    [DataRow(@"1
2
3
4
5
7
8
9
10
11", "44")]
    public void SolvePart2(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartTwo(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }
}
