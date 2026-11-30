// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Numerics;

/// <summary>Represents an inclusive range with fixed endpoints.</summary>
public readonly record struct SimpleRange<TNumber>
    where TNumber : struct, INumber<TNumber>
{
    public SimpleRange(TNumber start, TNumber end)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(start, end, nameof(start));
        this.Start = start;
        this.End = end;
    }

    public TNumber Start { get; }

    public TNumber End { get; }

    /// <summary>Gets the inclusive length, or throws if it does not fit in the number type.</summary>
    public TNumber Length => checked(this.End - this.Start + TNumber.One);

    public bool Contains(TNumber value)
        => value >= this.Start && value <= this.End;

    public bool Contains(SimpleRange<TNumber> other)
        => this.Start <= other.Start && this.End >= other.End;

    public bool Intersects(SimpleRange<TNumber> other)
        => this.Start <= other.End && other.Start <= this.End;

    public SimpleRange<TNumber> Intersection(SimpleRange<TNumber> other)
    {
        if (!this.Intersects(other))
        {
            throw new InvalidOperationException("Ranges do not intersect.");
        }

        var newStart = TNumber.Max(this.Start, other.Start);
        var newEnd = TNumber.Min(this.End, other.End);
        return new SimpleRange<TNumber>(newStart, newEnd);
    }

    /// <summary>Returns the smallest range containing both ranges, including any gap between them.</summary>
    public SimpleRange<TNumber> Combine(SimpleRange<TNumber> other)
    {
        var newStart = TNumber.Min(this.Start, other.Start);
        var newEnd = TNumber.Max(this.End, other.End);
        return new SimpleRange<TNumber>(newStart, newEnd);
    }

    public RangeEnumerator<TNumber> GetEnumerator()
        => new(this.Start, this.End);

    public void Deconstruct(out TNumber start, out TNumber end)
    {
        start = this.Start;
        end = this.End;
    }
}
