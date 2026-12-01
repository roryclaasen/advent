// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared.Tests;

using System;
using System.Diagnostics.CodeAnalysis;
using AdventOfCode.Problem;

public abstract class SolverBaseTests<TSolver> where TSolver : IProblemSolver, new()
{
    protected TSolver Solver { get; private set; }

    [TestInitialize]
    [MemberNotNull(nameof(Solver))]
    public virtual void Initialize()
    {
        this.Solver = new TSolver();
    }

    [TestCleanup]
    public virtual void Cleanup()
    {
        if (this.Solver is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }
}
