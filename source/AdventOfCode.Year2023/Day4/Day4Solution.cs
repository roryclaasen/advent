// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2023;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2023, 4, "Scratchcards")]
public partial class Day4Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        static int CalculatePoints(ScratchCard card)
        {
            if (card.NumbersThatWon.Count <= 0)
            {
                return 0;
            }

            return Enumerable
                .Range(1, card.NumbersThatWon.Count - 1)
                .Aggregate(1, static (s, i) => s * 2);
        }

        return ParseInput(input).Sum(CalculatePoints);
    }

    public object? PartTwo(string input)
    {
        var cards = ParseInput(input);
        var totalCount = cards.ToDictionary(static c => c.Id, static _ => 1);
        foreach (var card in cards)
        {
            var numCards = totalCount[card.Id];
            for (var i = 0; i < card.NumbersThatWon.Count; i++)
            {
                var key = card.Id + 1 + i;
                if (totalCount.ContainsKey(key))
                {
                    totalCount[key] += numCards;
                }
            }
        }

        return totalCount.Values.Sum();
    }

    private static IEnumerable<ScratchCard> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            var match = CardRegex().Match(line);
            if (match.Success)
            {
                var id = int.Parse(match.Groups["Id"].Value);
                var winning = match.Groups["Winning"].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
                var picked = match.Groups["Picked"].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
                yield return new ScratchCard(id, winning, picked);
            }
            else
            {
                throw new FormatException($"Unable to parse line: {line}");
            }
        }
    }

    [GeneratedRegex(@"Card +(?<Id>\d+):(?<Winning>(?: +\d+)+) \|(?<Picked>(?: +\d+)+)")]
    private static partial Regex CardRegex();

    private record ScratchCard(int Id, IReadOnlyCollection<int> WinningNumbers, IReadOnlyCollection<int> PickedNumbers)
    {
        public IReadOnlyCollection<int> NumbersThatWon => [.. this.PickedNumbers.Where(this.IsWinningNumber)];

        private bool IsWinningNumber(int number) => this.WinningNumbers.Contains(number);
    }
}
