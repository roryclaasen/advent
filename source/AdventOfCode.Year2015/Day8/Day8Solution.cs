// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015;

using System;
using System.Globalization;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;
using LinkDotNet.StringBuilder;

[Problem(2015, 8, "Matchsticks")]
public sealed partial class Day8Solution : IProblemSolver
{
    public object? PartOne(string input)
        => input.Lines().Sum(static line => line.Length - Decode(line).Length);

    public object? PartTwo(string input)
        => input.Lines().Sum(static line => Encode(line).Length - line.Length);

    private static string Decode(string input)
    {
        if (!input.StartsWith('"') || !input.EndsWith('"'))
        {
            throw new FormatException("Invalid input string");
        }

        var trimed = input[1..^1];
        using var sb = new ValueStringBuilder();
        for (var i = 0; i < trimed.Length;)
        {
            var currentHead = trimed[i];
            if (currentHead == '\\')
            {
                if (i == trimed.Length - 1)
                {
                    throw new FormatException("Invalid escape sequence (Out Of Bounds)");
                }

                var next = trimed[i + 1];
                if (next == '\\' || next == '"')
                {
                    sb.Append(next);
                    i += 2;
                }
                else if (next == 'x')
                {
                    var hex = trimed[(i + 2)..(i + 4)];
                    var decValue = uint.Parse(hex, NumberStyles.HexNumber);
                    var character = Convert.ToChar(decValue);
                    sb.Append(character);
                    i += 4;
                }
                else
                {
                    throw new FormatException("Invalid escape sequence");
                }
            }
            else
            {
                sb.Append(currentHead);
                i++;
            }
        }

        return sb.ToString();
    }

    private static string Encode(string input)
    {
        using var sb = new ValueStringBuilder();
        sb.Append('"');
        foreach (var character in input)
        {
            var encodedChar = character switch
            {
                '"' => @"\""",
                '\\' => @"\\",
                _ => character.ToString()
            };

            sb.Append(encodedChar);
        }

        sb.Append('"');
        return sb.ToString();
    }
}
