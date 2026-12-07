// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Problem;

public interface IProblemDetails
{
    /// <summary>The year of the problem.</summary>
    int Year { get; }

    /// <summary>The day of the problem.</summary>
    int Day { get; }

    /// <summary>The name of the problem.</summary>
    string Name { get; }
}
