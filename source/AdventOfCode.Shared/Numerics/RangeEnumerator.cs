// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;

/// <summary>Enumerates an inclusive range in steps of one. Descending ranges are empty.</summary>
public ref struct RangeEnumerator<TNumber> : IEnumerator<TNumber>
    where TNumber : struct, INumber<TNumber>
{
    private readonly TNumber start;
    private readonly TNumber end;

    private TNumber current;
    private bool started;
    private bool finished;

    public RangeEnumerator(TNumber start, TNumber end)
    {
        this.start = start;
        this.end = end;

        this.current = default;
        this.started = false;
        this.finished = false;
    }

    public readonly TNumber Current => this.current;

    readonly object IEnumerator.Current => this.current;

    public readonly RangeEnumerator<TNumber> GetEnumerator() => this;

    public bool MoveNext()
    {
        if (this.finished)
        {
            return false;
        }

        if (!this.started)
        {
            this.started = true;
            this.current = this.start;
            this.finished = !(this.start <= this.end);
            return !this.finished;
        }

        if (this.current >= this.end)
        {
            this.finished = true;
            return false;
        }

        var next = checked(this.current + TNumber.One);
        if (next <= this.current)
        {
            throw new InvalidOperationException("The number type cannot advance this range by one.");
        }

        if (next > this.end)
        {
            this.finished = true;
            return false;
        }

        this.current = next;
        return true;
    }

    public void Reset()
    {
        this.current = default;
        this.started = false;
        this.finished = false;
    }

    readonly void IDisposable.Dispose() { }
}
