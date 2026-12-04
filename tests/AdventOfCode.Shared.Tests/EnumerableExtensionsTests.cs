// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

[TestClass]
public sealed class EnumerableExtensionsTests
{
    [TestMethod]
    public void CombinationsEnumeratesTheSourceOnceAndPreservesOrder()
    {
        var combinations = SinglePass(1, 2, 3, 4).Combinations(3).ToArray();

        Assert.AreSequenceEqual(["1,2,3", "1,2,4", "1,3,4", "2,3,4"], combinations.Select(static c => string.Join(',', c)));
    }

    [TestMethod]
    public void CombinationsHandlesZeroOversizedAndDuplicateInputs()
    {
        int[] pair = [1, 2];
        int[] duplicates = [1, 1, 2];
        Assert.IsEmpty(Assert.ContainsSingle(Array.Empty<int>().Combinations(0).ToArray()));
        Assert.IsEmpty(pair.Combinations(3).ToArray());
        Assert.AreSequenceEqual(["1,1", "1,2", "1,2"], duplicates.Combinations(2).Select(c => string.Join(',', c)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => pair.Combinations(-1).ToArray());
    }

    [TestMethod]
    public void PermutationsEnumeratesTheSourceOnceAndReturnsIndependentResults()
    {
        var permutations = SinglePass("a", "b", "c").EnumeratePermutations().ToArray();

        Assert.AreSequenceEqual(["abc", "acb", "bac", "bca", "cab", "cba"], permutations.Select(static p => string.Concat(p)));
        permutations[0][0] = "changed";
        Assert.AreEqual("acb", string.Concat(permutations[1]));
        string[] pair = ["a", "b"];
        Assert.AreSequenceEqual(["ab", "ba"], pair.Permutations().Select(static p => string.Concat(p)));
    }

    [TestMethod]
    public void PermutationsHonorsFixedEndpoints()
    {
        string[] values = ["a", "b", "c", "d"];
        string[] single = ["a"];
        string[] duplicates = ["a", "a"];
        Assert.AreSequenceEqual(["abcd", "acbd"], values.EnumeratePermutations("a", "d").Select(p => string.Concat(p)));
        Assert.IsEmpty(values.EnumeratePermutations("a", "a").ToArray());
        Assert.AreSequenceEqual(["a"], single.EnumeratePermutations("a", "a").Select(p => string.Concat(p)));
        Assert.AreEqual(0, Array.Empty<string>().EnumeratePermutations().Single().Count);
        Assert.ThrowsExactly<ArgumentException>(() => values.EnumeratePermutations("missing").ToArray());
        Assert.ThrowsExactly<ArgumentException>(() => values.EnumeratePermutations(end: "missing").ToArray());
        Assert.ThrowsExactly<ArgumentException>(() => duplicates.EnumeratePermutations().ToArray());
    }

    [TestMethod]
    [DataRow("cab", null, null, "cab|cba|acb|abc|bca|bac")]
    [DataRow("cab", "a", null, "acb|abc")]
    [DataRow("cab", null, "a", "cba|bca")]
    [DataRow("cab", "b", "c", "bac")]
    [DataRow("ebdac", "d", "b", "deacb|decab|daecb|daceb|dceab|dcaeb")]
    [DataRow("cab", "a", "a", null)]
    [DataRow("", null, null, "")]
    [DataRow("a", "a", "a", "a")]
    [DataRow("ab", "b", "a", "ba")]
    public void PermutationApisPreserveInputOrderAndFixedEndpoints(string input, string? start, string? end, string? expected)
    {
        var values = input.Select(static c => c.ToString()).ToArray();
        var expectedPermutations = expected is null ? [] : expected.Split('|');
        var callbackResults = new List<string>();

        SinglePass(values).ForEachPermutation(
            permutation => callbackResults.Add(string.Concat(permutation.ToArray())),
            start,
            end);

        Assert.AreSequenceEqual(expectedPermutations, callbackResults);
        Assert.AreSequenceEqual(expectedPermutations, values.EnumeratePermutations(start, end).Select(static p => string.Concat(p)));
        Assert.AreEqual(input, string.Concat(values));
    }

    [TestMethod]
    public void PermutationCallbackRejectsNullCallbacksAndPropagatesFailures()
    {
        string[] values = ["a", "b", "c"];
        var failure = new InvalidOperationException("Stop processing permutations.");
        var calls = 0;

        Assert.ThrowsExactly<ArgumentNullException>(() => values.ForEachPermutation(null!));
        var actual = Assert.ThrowsExactly<InvalidOperationException>(() => values.ForEachPermutation(_ =>
        {
            calls++;
            throw failure;
        }));

        Assert.AreSame(failure, actual);
        Assert.AreEqual(1, calls);
    }

    [TestMethod]
    public void ToRangeReadsOnlyOnePassAndRequiresExactlyTwoValues()
    {
        int[] single = [1];
        int[] triple = [1, 2, 3];
        Assert.AreEqual(new Range(2, 5), SinglePass(2, 5).ToRange());
        Assert.ThrowsExactly<ArgumentException>(() => Array.Empty<int>().ToRange());
        Assert.ThrowsExactly<ArgumentException>(() => single.ToRange());
        Assert.ThrowsExactly<ArgumentException>(() => triple.ToRange());
    }

    [TestMethod]
    public void EightNeighborsPreservesCardinalThenDiagonalOrder()
    {
        (int X, int Y)[] expected = [(3, 3), (1, 3), (2, 4), (2, 2), (3, 4), (1, 2), (3, 2), (1, 4)];

        Assert.AreSequenceEqual(expected, (2, 3).EightNeighbors());
        Assert.AreSequenceEqual(expected.Select(static p => new Vector2(p.X, p.Y)), new Vector2(2, 3).EightNeighbors());
    }

    private static IEnumerable<T> SinglePass<T>(params T[] values)
    {
        var enumerated = false;
        return Enumerate();

        IEnumerable<T> Enumerate()
        {
            if (enumerated)
            {
                throw new InvalidOperationException("The source cannot be enumerated twice.");
            }

            enumerated = true;
            foreach (var value in values)
            {
                yield return value;
            }
        }
    }
}
