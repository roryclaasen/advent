// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026.Tests;

using AdventOfCode.Shared;
using AdventOfCode.Shared.Tests;

[TestClass]
public class Day3SolutionTests : SolverBaseTests<Day3Solution>
{
    [TestMethod]
    [DataRow(@"#...#
.....
.....
.....
#...#", "1")]
    [DataRow(@".#..#
.....
.....
.#..#
.....", "1")]
    [DataRow(@".....
.....
.##..
.##..
.....", "1")]
    [DataRow(@"#.###
.##.#
##.##
.#.#.
.##.#", "1")]
    [DataRow(@"#..#
.##.
.##.
#..#", "2")]
    [DataRow(@"#...#
.....
..#.#
.....
#.#.#", "2")]
    [DataRow(@"#...#..
.......
..#...#
.......
#...#..
.......
..#...#", "2")]
    [DataRow(@".##..
.##.#
.....
#.##.
..##.", "2")]
    [DataRow(@"#.#.#
.....
#.#.#
.....
#.#.#", "5")]
    [DataRow(@"#####
#####
#####
#####
#####", "30")]

    public void SolvePart1(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartOne(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }

    [TestMethod]
    [DataRow(@"#...#
.....
.....
.....
#...#", "1")]
    [DataRow(@".#...
....#
.....
#....
...#.", "1")]
    [DataRow(@"..#..
.....
#...#
.....
..#..", "1")]
    [DataRow(@"....#..
.......
#......
.......
......#
.......
..#....", "1")]
    [DataRow(@"#..#..#
.......
.......
#..#..#
.......
.......
#..#..#", "6")]
    [DataRow(@"..#....
....#..
.#....#
...#...
#....#.
..#....
....#..", "6")]
    [DataRow(@"#.###
.##.#
##.##
.#.#.
.##.#", "5")]
    [DataRow(@"#######
#######
#######
#######
#######
#######
#######", "196")]
    public void SolvePart2(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartTwo(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }
}
