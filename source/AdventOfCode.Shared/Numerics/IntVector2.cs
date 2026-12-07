// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Numerics;
using System.Runtime.CompilerServices;

/// <summary>Represents an immutable pair of integer coordinates.</summary>
public readonly struct IntVector2 : IEquatable<IntVector2>
{
    public static readonly IntVector2 Zero;

    public static readonly IntVector2 One = new(1, 1);

    public static readonly IntVector2 UnitX = new(1, 0);

    public static readonly IntVector2 UnitY = new(0, 1);

    public int X { get; }

    public int Y { get; }

    /// <summary>Creates a vector from exactly two integers.</summary>
    public IntVector2(int x, int y)
    {
        this.X = x;
        this.Y = y;
    }

    /// <summary>Creates a vector from exactly two integers in X, Y order.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The span does not contain exactly two integers.</exception>
    public IntVector2(ReadOnlySpan<int> values)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(values.Length, 2, nameof(values));

        this.X = values[0];
        this.Y = values[1];
    }

    /// <summary>Adds the supplied values to the corresponding coordinates.</summary>
    public IntVector2 Add(int x, int y) => new(this.X + x, this.Y + y);

    /// <summary>Adds the corresponding coordinates of another vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IntVector2 Add(IntVector2 other) => this.Add(other.X, other.Y);

    /// <summary>Subtracts the supplied values from the corresponding coordinates.</summary>
    public IntVector2 Subtract(int x, int y) => new(this.X - x, this.Y - y);

    /// <summary>Subtracts the corresponding coordinates of another vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IntVector2 Subtract(IntVector2 other) => this.Subtract(other.X, other.Y);

    /// <summary>Multiplies each coordinate by the corresponding supplied value.</summary>
    public IntVector2 Multiply(int x, int y) => new(this.X * x, this.Y * y);

    /// <summary>Multiplies the corresponding coordinates of two vectors.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IntVector2 Multiply(IntVector2 other) => this.Multiply(other.X, other.Y);

    /// <summary>Multiplies both coordinates by the supplied value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IntVector2 Multiply(int scalar) => this.Multiply(scalar, scalar);

    /// <summary>Divides each coordinate, truncating the result toward zero.</summary>
    public IntVector2 Divide(int x, int y) => new(this.X / x, this.Y / y);

    /// <summary>Divides by the corresponding coordinates of another vector, truncating toward zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IntVector2 Divide(IntVector2 other) => this.Divide(other.X, other.Y);

    /// <summary>Divides both coordinates by the supplied value, truncating toward zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IntVector2 Divide(int scalar) => this.Divide(scalar, scalar);

    /// <summary>Returns whether the coordinates fall within inclusive minimums and exclusive maximums.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool WithinBounds(IntVector2 min, IntVector2 max)
        => this.WithinBounds(min.X, min.Y, max.X, max.Y);

    /// <summary>Returns whether the coordinates fall within the rectangle at the supplied start position.</summary>
    public bool WithinBounds(IntVector2 start, int width, int height)
        => this.X >= start.X && this.X < (long)start.X + width
        && this.Y >= start.Y && this.Y < (long)start.Y + height;

    /// <summary>Returns whether the coordinates fall within inclusive minimums and exclusive maximums.</summary>
    public bool WithinBounds(int x1, int y1, int x2, int y2)
        => this.X >= x1 && this.X < x2 && this.Y >= y1 && this.Y < y2;

    /// <summary>Returns whether the coordinates fall within the supplied dimensions, starting at zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool WithinBounds(int width, int height)
        => this.WithinBounds(0, 0, width, height);

    /// <summary>Returns whether another vector has the same coordinates.</summary>
    public bool Equals(IntVector2 other) => this.X == other.X && this.Y == other.Y;

    /// <summary>Returns whether the supplied object is an integer vector with the same coordinates.</summary>
    public override bool Equals(object? obj) => obj is IntVector2 other && this.Equals(other);

    /// <summary>Returns a hash code based on both coordinates.</summary>
    public override int GetHashCode() => HashCode.Combine(this.X, this.Y);

    /// <summary>Returns the coordinates in the form &lt;X, Y&gt;.</summary>
    public override string ToString() => $"<{this.X}, {this.Y}>";

    /// <summary>Copies the coordinates to separate output values.</summary>
    public void Deconstruct(out int x, out int y)
    {
        x = this.X;
        y = this.Y;
    }

    /// <summary>Converts the coordinates to floating-point values, which can lose integer precision.</summary>
    public static implicit operator Vector2(IntVector2 vector) => new(vector.X, vector.Y);

    /// <summary>Converts floating-point coordinates to integers, truncating toward zero.</summary>
    /// <exception cref="OverflowException">A coordinate is non-finite or outside the integer range.</exception>
    public static explicit operator IntVector2(Vector2 vector) => new((int)vector.X, (int)vector.Y);

    /// <summary>Creates a vector from a tuple of X and Y coordinates.</summary>
    public static implicit operator IntVector2(ValueTuple<int, int> tuple) => new(tuple.Item1, tuple.Item2);

    /// <summary>Returns whether two vectors have the same coordinates.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(IntVector2 left, IntVector2 right) => left.Equals(right);

    /// <summary>Returns whether two vectors differ in at least one coordinate.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(IntVector2 left, IntVector2 right) => !left.Equals(right);

    /// <summary>Adds the corresponding coordinates of two vectors.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntVector2 operator +(IntVector2 left, IntVector2 right) => left.Add(right);

    /// <summary>Subtracts the right vector's coordinates from the left vector's coordinates.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntVector2 operator -(IntVector2 left, IntVector2 right) => left.Subtract(right);

    /// <summary>Returns the vector unchanged.</summary>
    public static IntVector2 operator +(IntVector2 vector) => vector;

    /// <summary>Negates both coordinates.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntVector2 operator -(IntVector2 vector) => Zero.Subtract(vector);

    /// <summary>Multiplies the corresponding coordinates of two vectors.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntVector2 operator *(IntVector2 left, IntVector2 right) => left.Multiply(right);

    /// <summary>Multiplies both coordinates by the supplied value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntVector2 operator *(IntVector2 vector, int scalar) => vector.Multiply(scalar);

    /// <summary>Multiplies both coordinates by the supplied value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntVector2 operator *(int scalar, IntVector2 vector) => vector.Multiply(scalar);

    /// <summary>Divides the left coordinates by the right coordinates, truncating toward zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntVector2 operator /(IntVector2 left, IntVector2 right) => left.Divide(right);

    /// <summary>Divides both coordinates by the supplied value, truncating toward zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntVector2 operator /(IntVector2 vector, int scalar) => vector.Divide(scalar);
}
