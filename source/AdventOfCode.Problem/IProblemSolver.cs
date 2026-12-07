// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Problem;

public interface IProblemSolver
{
    /// <summary>Solves part one of the problem.</summary>
    /// <param name="input">The input string for the problem.</param>
    /// <returns>The result; <see langword="null"/> if not implemented.</returns>
    object? PartOne(string input);

    /// <summary>Solves part two of the problem.</summary>
    /// <param name="input">The input string for the problem.</param>
    /// <returns>The result; <see langword="null"/> if not implemented.</returns>
    object? PartTwo(string input);
}
