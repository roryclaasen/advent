// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2023.Tests;

using System.Linq;
using AdventOfCode.Shared;
using AdventOfCode.Shared.Tests;

[TestClass]
public class Day5SolutionTests : SolverBaseTests<Day5Solution>
{
    [TestMethod]
    [DataRow(10L, true, 100L)]
    [DataRow(11L, true, 101L)]
    [DataRow(12L, false, 0L)]
    [DataRow(9L, false, 0L)]
    public void MapRangeUsesItsLengthAsAnInclusiveRange(long source, bool expectedMapped, long expectedDestination)
    {
        var map = new Day5Solution.MapRange(100, 10, 2);

        Assert.AreEqual(expectedMapped, map.TryGetDestination(source, out var destination));
        Assert.AreEqual(expectedMapped ? expectedDestination : (long?)null, destination);
    }

    [TestMethod]
    public void RangeSplittingPreservesSingleValueIntersectionsAndUnmappedEndpoints()
    {
        var node = new Day5Solution.TreeNode(10, 12);
        node.Populate([[new Day5Solution.MapRange(100, 11, 1)]]);

        Assert.AreSequenceEqual(
            [new SimpleRange<long>(10, 10), new SimpleRange<long>(12, 12), new SimpleRange<long>(100, 100)],
            node.Children.OrderBy(static child => child.Start).Select(static child => new SimpleRange<long>(child.Start, child.End)));
    }

    [TestMethod]
    [DataRow(9L, 9L)]
    [DataRow(10L, 100L)]
    [DataRow(11L, 11L)]
    public void RangeSplittingPreservesSingleSeedRanges(long seed, long expectedLocation)
    {
        var node = new Day5Solution.TreeNode(seed, seed);
        node.Populate([[new Day5Solution.MapRange(100, 10, 1)]]);

        var child = Assert.ContainsSingle(node.Children);
        Assert.AreEqual(expectedLocation, child.Start);
        Assert.AreEqual(expectedLocation, child.End);
    }

    [TestMethod]
    [DataRow(@"seeds: 79 14 55 13

seed-to-soil map:
50 98 2
52 50 48

soil-to-fertilizer map:
0 15 37
37 52 2
39 0 15

fertilizer-to-water map:
49 53 8
0 11 42
42 0 7
57 7 4

water-to-light map:
88 18 7
18 25 70

light-to-temperature map:
45 77 23
81 45 19
68 64 13

temperature-to-humidity map:
0 69 1
1 0 69

humidity-to-location map:
60 56 37
56 93 4", "35")]
    public void SolvePart1(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartOne(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }

    [TestMethod]
    [DataRow(@"seeds: 79 14 55 13

seed-to-soil map:
50 98 2
52 50 48

soil-to-fertilizer map:
0 15 37
37 52 2
39 0 15

fertilizer-to-water map:
49 53 8
0 11 42
42 0 7
57 7 4

water-to-light map:
88 18 7
18 25 70

light-to-temperature map:
45 77 23
81 45 19
68 64 13

temperature-to-humidity map:
0 69 1
1 0 69

humidity-to-location map:
60 56 37
56 93 4", "46")]
    public void SolvePart2(string input, string answer)
    {
        var solvedAnswer = this.Solver.PartTwo(input.NormalizeUnixLineEndings())?.ToString();
        Assert.AreEqual(answer, solvedAnswer);
    }
}
