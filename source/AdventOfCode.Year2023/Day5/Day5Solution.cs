// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Year2023;

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using AdventOfCode.Problem;
using AdventOfCode.Shared;

[Problem(2023, 5, "If You Give A Seed A Fertilizer")]
public sealed partial class Day5Solution : IProblemSolver
{
    public object? PartOne(string input)
    {
        var parsedInput = ParseInput(input);

        long GetLocation(long source)
        {
            var lastLocation = source;
            foreach (var current in parsedInput.Maps)
            {
                lastLocation = GetNextValue(current, lastLocation);
            }

            return lastLocation;
        }

        static long GetNextValue(List<MapRange> range, long source)
        {
            foreach (var mapRange in range)
            {
                if (mapRange.TryGetDestination(source, out var destination))
                {
                    return destination.Value;
                }
            }

            return source;
        }

        return parsedInput.Seeds.Min(GetLocation);
    }

    public object? PartTwo(string input)
    {
        var parsedInput = ParseInput(input);
        var seeds = parsedInput.Seeds;

        var bag = new TreeNode(0, long.MaxValue);
        for (var i = 0; i < seeds.Length; i += 2)
        {
            var node = new TreeNode(seeds[i], seeds[i] + seeds[i + 1] - 1);
            node.Populate(parsedInput.Maps);
            bag.Children.Add(node);
        }

        return bag
            .Flatten()
            .Where(n => n.Depth >= parsedInput.Maps.Count)
            .Min(n => n.Start);
    }

    private static InputRecord ParseInput(string input)
    {
        var parts = input.Lines(2);
        var seeds = parts[0].Replace("seeds: ", string.Empty).Split(" ").Select(long.Parse).ToArray();

        List<MapRange> GetRange(int index, string header)
        {
            var range = ParseMapRanges(parts![index], header).ToList();
            range.Sort();
            return range;
        }

        return new InputRecord(
            seeds,
            [
                GetRange(1, "seed-to-soil map:"),
                GetRange(2, "soil-to-fertilizer map:"),
                GetRange(3, "fertilizer-to-water map:"),
                GetRange(4, "water-to-light map:"),
                GetRange(5, "light-to-temperature map:"),
                GetRange(6, "temperature-to-humidity map:"),
                GetRange(7, "humidity-to-location map:")
            ]);
    }

    private static IEnumerable<MapRange> ParseMapRanges(string input, string header)
    {
        var lines = input.Lines();
        if (lines[0] != header)
        {
            throw new FormatException($"Expected header {header} but got {lines[0]}");
        }

        foreach (var line in lines.Skip(1))
        {
            var parts = line.Split(" ").Select(long.Parse).ToArray();
            yield return new MapRange(parts[0], parts[1], parts[2]);
        }
    }

    internal record class MapRange(long Destination, long Source, long Length) : IComparable<MapRange>
    {
        public SimpleRange<long> SourceRange { get; } = new(Source, checked(Source + (Length - 1)));

        public int CompareTo(MapRange? other)
        {
            if (other is null)
            {
                return 1;
            }

            var diff = this.Source - other.Source;
            return diff switch
            {
                > 0 => 1,
                0 => 0,
                < 0 => -1,
            };
        }

        internal bool TryGetDestination(long source, [NotNullWhen(true)] out long? destination)
        {
            if (!this.SourceRange.Contains(source))
            {
                destination = null;
                return false;
            }

            destination = this.Destination + (source - this.Source);
            return true;
        }
    }

    private record InputRecord(long[] Seeds, List<List<MapRange>> Maps);

    internal class TreeNode(long start, long end, int depth = 0)
    {
        private readonly SimpleRange<long> range = new(start, end);

        public long Start => this.range.Start;

        public long End => this.range.End;

        public int Depth { get; } = depth;

        public List<TreeNode> Children { get; } = [];

        public void Populate(List<List<MapRange>> maps)
        {
            if (this.Depth >= maps.Count)
            {
                return;
            }

            var mapped = new List<SimpleRange<long>>();
            var unmapped = new List<SimpleRange<long>>
            {
                this.range
            };

            foreach (var map in maps[this.Depth])
            {
                var unmappedTemp = new List<SimpleRange<long>>();
                foreach (var fragment in unmapped)
                {
                    if (!fragment.Intersects(map.SourceRange))
                    {
                        unmappedTemp.Add(fragment);
                        continue;
                    }

                    var intersection = fragment.Intersection(map.SourceRange);
                    mapped.Add(new SimpleRange<long>(
                        intersection.Start - map.Source + map.Destination,
                        intersection.End - map.Source + map.Destination));

                    if (fragment.Start < intersection.Start)
                    {
                        unmappedTemp.Add(new SimpleRange<long>(fragment.Start, intersection.Start - 1));
                    }

                    if (intersection.End < fragment.End)
                    {
                        unmappedTemp.Add(new SimpleRange<long>(intersection.End + 1, fragment.End));
                    }
                }

                unmapped = unmappedTemp;
            }

            foreach (var (start, end) in mapped)
            {
                var node = new TreeNode(start, end, this.Depth + 1);
                node.Populate(maps);
                this.Children.Add(node);
            }

            foreach (var (start, end) in unmapped)
            {
                var node = new TreeNode(start, end, this.Depth + 1);
                node.Populate(maps);
                this.Children.Add(node);
            }
        }

        public IEnumerable<TreeNode> Flatten()
        {
            yield return this;

            foreach (var child in this.Children.SelectMany(static c => c.Flatten()))
            {
                yield return child;
            }
        }
    }
}
