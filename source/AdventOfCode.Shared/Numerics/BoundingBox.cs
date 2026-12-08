// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;

/// <summary>Represents an immutable 2D integer rectangle with inclusive minimum and exclusive maximum edges.</summary>
/// <remarks>Dimensions must fit in a nonnegative integer. Zero-sized boxes contain no points and intersect no boxes.</remarks>
public readonly record struct BoundingBox
{
    /// <summary>Creates a box at the origin with the supplied dimensions.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A dimension is negative.</exception>
    public BoundingBox(int width, int height) : this(IntVector2.Zero, width, height)
    {
    }

    /// <summary>Creates a box at the supplied position with the supplied dimensions.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A dimension is negative.</exception>
    public BoundingBox(int x, int y, int width, int height) : this(new IntVector2(x, y), width, height)
    {
    }

    /// <summary>Creates a box at the supplied position with the supplied dimensions.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A dimension is negative.</exception>
    public BoundingBox(IntVector2 position, int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(width);
        ArgumentOutOfRangeException.ThrowIfNegative(height);

        this.Min = position;
        this.Max = new IntVector2(position.X + width, position.Y + height);
    }

    /// <summary>Creates a box from ordered inclusive minimum and exclusive maximum coordinates.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A maximum coordinate is less than its minimum.</exception>
    public BoundingBox(IntVector2 min, IntVector2 max)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(max.X, min.X, nameof(max));
        ArgumentOutOfRangeException.ThrowIfLessThan(max.Y, min.Y, nameof(max));

        this.Min = min;
        this.Max = max;
    }

    /// <summary>Gets the inclusive minimum coordinates.</summary>
    public IntVector2 Min { get; }

    /// <summary>Gets the exclusive maximum coordinates.</summary>
    public IntVector2 Max { get; }

    /// <summary>Gets the horizontal extent.</summary>
    public int Width => this.Max.X - this.Min.X;

    /// <summary>Gets the vertical extent.</summary>
    public int Height => this.Max.Y - this.Min.Y;

    /// <summary>Gets the number of square units covered by the box.</summary>
    public long Area => (long)this.Width * this.Height;

    /// <summary>Gets whether either dimension is zero.</summary>
    public bool IsEmpty => this.Min.X == this.Max.X || this.Min.Y == this.Max.Y;

    /// <summary>Returns whether the point is inside the box, excluding its maximum edges.</summary>
    public bool Contains(IntVector2 point) => point.WithinBounds(this.Min, this.Max);

    /// <summary>Returns whether the point is inside the box, excluding its maximum edges.</summary>
    public bool Contains(int x, int y) => this.Contains(new IntVector2(x, y));

    /// <summary>Returns whether both extents of the other box lie within this box, including equal edges.</summary>
    /// <remarks>Empty boxes are contained only when their coordinates satisfy the same extent comparisons.</remarks>
    public bool Contains(BoundingBox other)
        => other.Min.X >= this.Min.X && other.Max.X <= this.Max.X
        && other.Min.Y >= this.Min.Y && other.Max.Y <= this.Max.Y;

    /// <summary>Returns whether this box's extents lie entirely within the supplied bounds.</summary>
    public bool WithinBounds(BoundingBox bounds) => bounds.Contains(this);

    /// <summary>Returns whether this box lies within the ordered minimum and maximum bounds.</summary>
    public bool WithinBounds(IntVector2 min, IntVector2 max) => this.WithinBounds(new BoundingBox(min, max));

    /// <summary>Returns whether this box lies within the rectangle at the supplied position.</summary>
    public bool WithinBounds(IntVector2 position, int width, int height)
        => this.WithinBounds(new BoundingBox(position, width, height));

    /// <summary>Returns whether this box lies within the supplied dimensions starting at the origin.</summary>
    public bool WithinBounds(int width, int height) => this.WithinBounds(new BoundingBox(width, height));

    /// <summary>Returns whether the boxes share positive area; touching edges or corners do not intersect.</summary>
    public bool Intersects(BoundingBox other)
        => !this.IsEmpty && !other.IsEmpty
        && this.Min.X < other.Max.X && other.Min.X < this.Max.X
        && this.Min.Y < other.Max.Y && other.Min.Y < this.Max.Y;

    /// <summary>Returns the positive-area box shared by both boxes.</summary>
    /// <exception cref="InvalidOperationException">The boxes do not share positive area.</exception>
    public BoundingBox Intersection(BoundingBox other)
    {
        if (!this.Intersects(other))
        {
            throw new InvalidOperationException("Bounding boxes do not intersect.");
        }

        return new BoundingBox(
            new IntVector2(Math.Max(this.Min.X, other.Min.X), Math.Max(this.Min.Y, other.Min.Y)),
            new IntVector2(Math.Min(this.Max.X, other.Max.X), Math.Min(this.Max.Y, other.Max.Y)));
    }

    /// <summary>Returns the smallest box enclosing both nonempty boxes, including any gap.</summary>
    /// <remarks>Empty boxes are ignored. If both boxes are empty, the other box is returned.</remarks>
    public BoundingBox Union(BoundingBox other)
    {
        if (this.IsEmpty)
        {
            return other;
        }

        if (other.IsEmpty)
        {
            return this;
        }

        return new BoundingBox(
            new IntVector2(Math.Min(this.Min.X, other.Min.X), Math.Min(this.Min.Y, other.Min.Y)),
            new IntVector2(Math.Max(this.Max.X, other.Max.X), Math.Max(this.Max.Y, other.Max.Y)));
    }

    /// <summary>Copies the inclusive minimum and exclusive maximum coordinates to separate outputs.</summary>
    public void Deconstruct(out IntVector2 min, out IntVector2 max)
    {
        min = this.Min;
        max = this.Max;
    }

    /// <summary>Copies the inclusive minimum and exclusive maximum coordinates to separate outputs.</summary>
    public void Deconstruct(out int x, out int y, out int width, out int height)
    {
        x = this.Min.X;
        y = this.Min.Y;
        width = this.Width;
        height = this.Height;
    }
}
