// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

namespace AdventOfCode.Shared;

public readonly record struct Road<T>(T From, T To, float Distance) where T : class;
