// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2020;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2020, 5, "Binary Boarding")]
public sealed partial class Day5Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var passes = ParseInput(input);
        return passes.Max(static p => p.SeatId);
    }

    public object? PartTwo(string input)
    {
        var passes = ParseInput(input);
        var seatIds = passes.Select(static p => p.SeatId).OrderBy(static id => id).ToArray();
        for (var i = 0; i < seatIds.Length - 1; i++)
        {
            if (seatIds[i + 1] - seatIds[i] == 2)
            {
                return seatIds[i] + 1;
            }
        }

        throw new InvalidOperationException("Seat not found");
    }

    private static IEnumerable<BoardingPass> ParseInput(string input)
    {
        foreach (var line in input.Lines())
        {
            yield return BoardingPass.Parse(line);
        }
    }

    private record BoardingPass(int Row, int Column, int SeatId)
    {
        public static BoardingPass Parse(string input)
        {
            var row = Convert.ToInt32(input[..7].Replace('F', '0').Replace('B', '1'), 2);
            var column = Convert.ToInt32(input[7..].Replace('L', '0').Replace('R', '1'), 2);
            var seatId = (row * 8) + column;
            return new BoardingPass(row, column, seatId);
        }
    }
}
