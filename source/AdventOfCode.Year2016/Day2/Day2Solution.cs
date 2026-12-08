// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2016;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;
using LinkDotNet.StringBuilder;

[Problem(2016, 2, "Bathroom Security")]
public sealed partial class Day2Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var keypad = new char[3, 3]
        {
            { '1', '2', '3' },
            { '4', '5', '6' },
            { '7', '8', '9' }
        };

        using var sb = new ValueStringBuilder();

        var x = 1;
        var y = 1;
        foreach (var line in ParseInput(input))
        {
            foreach (var direction in line)
            {
                var step = direction.ToIntVector();
                x = Math.Clamp(x + step.X, 0, 2);
                y = Math.Clamp(y + step.Y, 0, 2);
            }

            sb.Append(keypad[y, x]);
        }

        return sb.ToString();
    }

    public object? PartTwo(string input)
    {
        var keypad = new char?[5, 5]
        {
            { null, null, '1', null, null },
            { null, '2', '3', '4', null },
            { '5', '6', '7', '8', '9' },
            { null, 'A', 'B', 'C', null },
            { null, null, 'D', null, null },
        };

        using var sb = new ValueStringBuilder();

        var x = 0;
        var y = 3;
        foreach (var line in ParseInput(input))
        {
            foreach (var direction in line)
            {
                var step = direction.ToIntVector();
                var nextX = Math.Clamp(x + step.X, 0, 4);
                var nextY = Math.Clamp(y + step.Y, 0, 4);

                if (keypad[nextY, nextX] != null)
                {
                    x = nextX;
                    y = nextY;
                }
            }

            sb.Append(keypad[y, x]!.Value);
        }

        return sb.ToString();
    }

    private static IEnumerable<IEnumerable<Direction>> ParseInput(string input)
        => input.Lines().Select(static l => l.Select(static c => (Direction)c));
}
