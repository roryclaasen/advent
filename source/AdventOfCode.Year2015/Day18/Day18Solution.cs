// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2015;

using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2015, 18, "Like a GIF For Your Yard")]
public sealed partial class Day18Solution : IProblemSolver
{
    public int GridSize { get; set; } = 100;

    public int Steps { get; set; } = 100;

    public object? PartOne(string input)
    {
        var grid = this.ParseInput(input);

        for (var i = 0; i < this.Steps; i++)
        {
            grid = this.ProcessGrid(grid);
        }

        return grid.Count(static b => b);
    }

    public object? PartTwo(string input)
    {
        var grid = this.ParseInput(input);

        void TurnOnCorners()
        {
            grid[0, 0] = true;
            grid[0, this.GridSize - 1] = true;
            grid[this.GridSize - 1, 0] = true;
            grid[this.GridSize - 1, this.GridSize - 1] = true;
        }

        TurnOnCorners();
        for (var i = 0; i < this.Steps; i++)
        {
            grid = this.ProcessGrid(grid);
            TurnOnCorners();
        }

        return grid.Count(static b => b);
    }

    private bool[,] ProcessGrid(bool[,] grid)
    {
        var newGrid = new bool[this.GridSize, this.GridSize];

        for (var y = 0; y < this.GridSize; y++)
        {
            for (var x = 0; x < this.GridSize; x++)
            {
                var neighbours = this.CountNeighbours(grid, x, y);

                if (grid[y, x])
                {
                    newGrid[y, x] = neighbours == 2 || neighbours == 3;
                }
                else
                {
                    newGrid[y, x] = neighbours == 3;
                }
            }
        }

        return newGrid;
    }

    private int CountNeighbours(bool[,] grid, int x, int y)
    {
        return (x, y).EightNeighbors()
            .Count(p => p.X >= 0 && p.X < this.GridSize && p.Y >= 0 && p.Y < this.GridSize && grid[p.Y, p.X]);
    }

    private bool[,] ParseInput(string input)
    {
        var lines = input.Lines();
        return Enumerable.Range(0, this.GridSize)
            .Select(y => lines[y][..this.GridSize])
            .ToMatrixBool();
    }
}
