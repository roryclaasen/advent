// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2016.Tests;

using AdventOfCode.Shared;
using AdventOfCode.Shared.Tests;

[TestClass]
public class Day8SolutionTests : SolverBaseTests<Day8Solution>
{
    [TestMethod]
    [DataRow("rect 3x2", "6")]
    [DataRow("rect 3x2\nrotate column x=1 by 1\nrotate row y=0 by 4\nrotate column x=1 by 1", "6")]
    public void SolvePart1(string input, string answer)
    {
        Assert.AreEqual(answer, this.Solver.PartOne(input.NormalizeUnixLineEndings())?.ToString());
    }
}
