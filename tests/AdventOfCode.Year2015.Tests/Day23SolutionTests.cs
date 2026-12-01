// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015.Tests;

using AdventOfCode.Shared;
using AdventOfCode.Shared.Tests;

[TestClass]
public class Day23SolutionTests : SolverBaseTests<Day23Solution>
{
    [TestMethod]
    [DataRow(@"inc a
inc a
inc b
hlf a
jie a, +2
jmp -3", "2")]
    [DataRow(@"inc b
jio b, +2
tpl b
inc b", "2")]
    public void SolvePart1(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartOne(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }
}
