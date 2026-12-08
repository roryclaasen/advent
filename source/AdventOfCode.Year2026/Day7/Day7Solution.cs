// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2026;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AdventOfCode.Problem;
using AdventOfCode.Shared;
using CommunityToolkit.HighPerformance;

[Problem(2026, 7, "Lava Flows")]
public sealed partial class Day7Solution : IProblemSolver
{
    [GeneratedRegex(@"^(?<Label>[A-Z]+) is at (?<X>[+-]?\d+),(?<Y>[+-]?\d+)$")]
    private static partial Regex LocationKnown { get; }

    [GeneratedRegex(@"^(?<Label>[A-Z]+) is (?<X>[+-]\d+),(?<Y>[+-]\d+) from (?<From>[A-Z]+)$")]
    private static partial Regex LocationRelative { get; }

    [GeneratedRegex(@"^(?<Label>[A-Z]+) is between (?<First>[A-Z]+) and (?<Second>[A-Z]+)$")]
    private static partial Regex LocationBetween { get; }

    public object? PartOne(string input) => Solve(input, "SHOVEL");

    public object? PartTwo(string input) => Solve(input, "X");

    private static string Solve(string input, string target)
    {
        var (labels, equations) = ParseInput(input);
        if (!labels.TryGetValue(target, out var targetColumn))
        {
            throw new InvalidOperationException($"No location definition found for '{target}'.");
        }

        var pivotColumns = ReduceEquations(equations);
        var targetRow = pivotColumns.IndexOf(targetColumn);
        var divisor = equations[targetRow, targetColumn];
        var (x, remainderX) = Math.DivRem(equations[targetRow, labels.Count], divisor);
        var (y, remainderY) = Math.DivRem(equations[targetRow, labels.Count + 1], divisor);
        if (remainderX != 0 || remainderY != 0)
        {
            throw new InvalidOperationException($"Location '{target}' does not have integer coordinates.");
        }

        return $"{x},{y}";
    }

    private static List<int> ReduceEquations(Span2D<int> equations)
    {
        var rowCount = equations.Height;
        var columnCount = equations.Width - 2;

        List<int> pivotColumns = [];
        for (var column = 0; column < columnCount && pivotColumns.Count < rowCount; column++)
        {
            var pivotRow = pivotColumns.Count;
            var bestRow = FindPivotRow(equations, pivotRow, column);
            if (equations[bestRow, column] == 0)
            {
                continue;
            }

            for (var entry = column; entry < columnCount + 2; entry++)
            {
                (equations[pivotRow, entry], equations[bestRow, entry]) = (equations[bestRow, entry], equations[pivotRow, entry]);
            }

            var pivot = equations.GetRowSpan(pivotRow);
            for (var otherRow = 0; otherRow < rowCount; otherRow++)
            {
                if (otherRow == pivotRow)
                {
                    continue;
                }

                EliminateVariable(equations.GetRowSpan(otherRow), pivot, column);
            }

            pivotColumns.Add(column);
        }

        return pivotColumns;
    }

    private static int FindPivotRow(ReadOnlySpan2D<int> equations, int startRow, int column)
    {
        var bestRow = startRow;
        for (var row = startRow + 1; row < equations.Height; row++)
        {
            if (equations[row, column] != 0 && (equations[bestRow, column] == 0 || Math.Abs(equations[row, column]) < Math.Abs(equations[bestRow, column])))
            {
                bestRow = row;
            }
        }

        return bestRow;
    }

    private static void EliminateVariable(Span<int> row, ReadOnlySpan<int> pivot, int column)
    {
        var factor = row[column];
        if (factor == 0)
        {
            return;
        }

        var divisor = MathUtils.Gcd(pivot[column], factor);
        var rowMultiplier = pivot[column] / divisor;
        var pivotMultiplier = factor / divisor;
        var rowDivisor = 0;
        for (var entry = 0; entry < row.Length; entry++)
        {
            var value = checked((rowMultiplier * row[entry]) - (pivotMultiplier * pivot[entry]));
            row[entry] = value;
            rowDivisor = MathUtils.Gcd(rowDivisor, value);
        }

        if (rowDivisor > 1)
        {
            for (var entry = 0; entry < row.Length; entry++)
            {
                row[entry] /= rowDivisor;
            }
        }
    }

    private static (Dictionary<string, int> Labels, int[,] Equations) ParseInput(string input)
    {
        var parsedEquations = input.Lines().Select(ParseInputLine).ToArray();
        var labels = parsedEquations
            .SelectMany(static equation => equation.Terms)
            .Select(static term => term.Label)
            .Distinct()
            .Select(static (label, index) => (Label: label, Index: index))
            .ToDictionary(static entry => entry.Label, static entry => entry.Index);

        var columnCount = labels.Count;
        var rowCount = parsedEquations.Length;
        var equations = new int[rowCount, columnCount + 2];
        for (var row = 0; row < rowCount; row++)
        {
            var equation = parsedEquations[row];
            foreach (var (label, coefficient) in equation.Terms)
            {
                equations[row, labels[label]] += coefficient;
            }

            equations[row, columnCount] = equation.Offset.X;
            equations[row, columnCount + 1] = equation.Offset.Y;
        }

        return (labels, equations);

        static LocationEquation ParseInputLine(string line)
        {
            var knownMatch = LocationKnown.Match(line);
            if (knownMatch.Success)
            {
                var label = knownMatch.Groups["Label"].Value;
                var x = int.Parse(knownMatch.Groups["X"].Value);
                var y = int.Parse(knownMatch.Groups["Y"].Value);
                return new LocationEquation([(label, 1)], new IntVector2(x, y));
            }

            var relativeMatch = LocationRelative.Match(line);
            if (relativeMatch.Success)
            {
                var label = relativeMatch.Groups["Label"].Value;
                var x = int.Parse(relativeMatch.Groups["X"].Value);
                var y = int.Parse(relativeMatch.Groups["Y"].Value);
                var from = relativeMatch.Groups["From"].Value;
                return new LocationEquation([(label, 1), (from, -1)], new IntVector2(x, y));
            }

            var betweenMatch = LocationBetween.Match(line);
            if (betweenMatch.Success)
            {
                var label = betweenMatch.Groups["Label"].Value;
                var first = betweenMatch.Groups["First"].Value;
                var second = betweenMatch.Groups["Second"].Value;
                return new LocationEquation([(label, 2), (first, -1), (second, -1)], IntVector2.Zero);
            }

            throw new InvalidOperationException($"Could not parse line: {line}");
        }
    }

    private record struct LocationEquation((string Label, int Coefficient)[] Terms, IntVector2 Offset);
}
