// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Analyzers;

using System;
using AdventOfCode.Problem;

internal readonly record struct ResourceInfo
{
    public ResourceInfo(string classNamespace, string className, string fileName, string? contents)
    {
        this.Namespace = classNamespace;
        this.ClassName = className;
        this.FileName = fileName;
        this.Contents = contents;
    }

    public readonly string Namespace { get; }

    public readonly string ClassName { get; }

    public readonly string FileName { get; }

    public readonly string? Contents { get; }

    public string Interface => this.FileName switch
    {
        nameof(IProblemInput.Input) => typeof(IProblemInput).FullName,
        nameof(IProblemExpectedResultPart1.Expected1) => typeof(IProblemExpectedResultPart1).FullName,
        nameof(IProblemExpectedResultPart2.Expected2) => typeof(IProblemExpectedResultPart2).FullName,
        _ => throw new NotImplementedException()
    };
}
