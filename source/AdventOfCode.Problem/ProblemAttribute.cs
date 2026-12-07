// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Problem;

using System;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class ProblemAttribute(int year, int day, string? name = null) : Attribute
{
    /// <inheritdoc cref="IProblemDetails.Year"/>
    public int Year { get; } = year;

    /// <inheritdoc cref="IProblemDetails.Day"/>
    public int Day { get; } = day;

    /// <inheritdoc cref="IProblemDetails.Name"/>
    public string? Name { get; } = name;
}
