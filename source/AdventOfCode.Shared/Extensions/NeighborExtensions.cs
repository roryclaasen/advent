// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

using System;
using System.Collections.Generic;
using System.Numerics;

public static class NeighborExtensions
{
    public static IEnumerable<IntVector2> EightNeighbors(this IntVector2 vector)
    {
        yield return vector + IntVector2.UnitX; // right
        yield return vector - IntVector2.UnitX; // left
        yield return vector + IntVector2.UnitY; // down
        yield return vector - IntVector2.UnitY; // up
        yield return vector + IntVector2.One; // down right
        yield return vector - IntVector2.One; // up left
        yield return vector + new IntVector2(1, -1); // up right
        yield return vector - new IntVector2(1, -1); // down left
    }

    public static IEnumerable<IntVector2> FourNeighbors(this IntVector2 vector)
    {
        yield return vector + IntVector2.UnitX; // right
        yield return vector - IntVector2.UnitX; // left
        yield return vector + IntVector2.UnitY; // down
        yield return vector - IntVector2.UnitY; // up
    }

    public static IEnumerable<IntVector2> CornerNeighbors(this IntVector2 vector)
    {
        yield return vector + IntVector2.One; // down right
        yield return vector - IntVector2.One; // up left
        yield return vector + new IntVector2(1, -1); // up right
        yield return vector - new IntVector2(1, -1); // down left
    }

    public static IEnumerable<Vector2> EightNeighbors(this Vector2 vector)
    {
        yield return vector + Vector2.UnitX;
        yield return vector - Vector2.UnitX;
        yield return vector + Vector2.UnitY;
        yield return vector - Vector2.UnitY;
        yield return vector + Vector2.One;
        yield return vector - Vector2.One;
        yield return vector + new Vector2(1, -1);
        yield return vector - new Vector2(1, -1);
    }

    public static IEnumerable<Vector2> FourNeighbors(this Vector2 vector)
    {
        yield return vector + Vector2.UnitX; // right
        yield return vector - Vector2.UnitX; // left
        yield return vector + Vector2.UnitY; // down
        yield return vector - Vector2.UnitY; // up
    }

    public static IEnumerable<Vector2> CornerNeighbors(this Vector2 vector)
    {
        yield return vector + Vector2.One; // down right
        yield return vector - Vector2.One; // up left
        yield return vector + new Vector2(1, -1); // up right
        yield return vector - new Vector2(1, -1); // down left
    }

    public static IEnumerable<(TNumber X, TNumber Y)> EightNeighbors<TNumber>(this ValueTuple<TNumber, TNumber> vector)
        where TNumber : struct, INumber<TNumber>
    {
        yield return (vector.Item1 + TNumber.One, vector.Item2);
        yield return (vector.Item1 - TNumber.One, vector.Item2);
        yield return (vector.Item1, vector.Item2 + TNumber.One);
        yield return (vector.Item1, vector.Item2 - TNumber.One);
        yield return (vector.Item1 + TNumber.One, vector.Item2 + TNumber.One);
        yield return (vector.Item1 - TNumber.One, vector.Item2 - TNumber.One);
        yield return (vector.Item1 + TNumber.One, vector.Item2 - TNumber.One);
        yield return (vector.Item1 - TNumber.One, vector.Item2 + TNumber.One);
    }

    public static IEnumerable<(TNumber X, TNumber Y)> FourNeighbors<TNumber>(this ValueTuple<TNumber, TNumber> vector)
        where TNumber : struct, INumber<TNumber>
    {
        yield return (vector.Item1 + TNumber.One, vector.Item2); // right
        yield return (vector.Item1 - TNumber.One, vector.Item2); // left
        yield return (vector.Item1, vector.Item2 + TNumber.One); // down
        yield return (vector.Item1, vector.Item2 - TNumber.One); // up
    }

    public static IEnumerable<(TNumber X, TNumber Y)> CornerNeighbors<TNumber>(this ValueTuple<TNumber, TNumber> vector)
        where TNumber : struct, INumber<TNumber>
    {
        yield return (vector.Item1 + TNumber.One, vector.Item2 + TNumber.One); // down right
        yield return (vector.Item1 - TNumber.One, vector.Item2 - TNumber.One); // up left
        yield return (vector.Item1 + TNumber.One, vector.Item2 - TNumber.One); // up right
        yield return (vector.Item1 - TNumber.One, vector.Item2 + TNumber.One); // down left
    }
}
