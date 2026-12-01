// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.

using System;
using System.CommandLine;
using System.Text;
using System.Threading;
using AdventOfCode.Cli;
using AdventOfCode.Cli.Commands;
using AdventOfCode.Cli.Finder;
using AdventOfCode.Cli.Runner;
using AdventOfCode.Shared;
using AdventOfCode.Year2015;
using AdventOfCode.Year2016;
using AdventOfCode.Year2017;
using AdventOfCode.Year2018;
using AdventOfCode.Year2019;
using AdventOfCode.Year2020;
using AdventOfCode.Year2022;
using AdventOfCode.Year2023;
using AdventOfCode.Year2024;
using AdventOfCode.Year2025;
using AdventOfCode.Year2026;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Spectre.Console;

Console.OutputEncoding = Encoding.UTF8;

using var app = BuildApplication();
await app.StartAsync().ConfigureAwait(false);

var rootCommand = app.Services.GetRequiredService<AdventOfCode.Cli.Commands.RootCommand>();
var applicationLifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();

try
{
    return await rootCommand.Parse(args).InvokeAsync(new InvocationConfiguration()
    {
        // Let the current puzzle part finish before cancellation stops further attempts.
        ProcessTerminationTimeout = Timeout.InfiniteTimeSpan,
#if DEBUG
        EnableDefaultExceptionHandler = !System.Diagnostics.Debugger.IsAttached
#else
        EnableDefaultExceptionHandler = true
#endif
    }, applicationLifetime.ApplicationStopping);
}
finally
{
    await app.StopAsync().ConfigureAwait(false);
}

static IHost BuildApplication()
{
    var builder = Host.CreateEmptyApplicationBuilder(null);
    builder.Services.AddSingleton<IAnsiConsole>(AnsiConsole.Console);
    builder.Services.AddSingleton<TimeProvider>(AdventTimeProvider.Instance);
    builder.Services.AddSingleton<AdventUri>();
    builder.Services.AddSingleton<SolutionFinder>();
    builder.Services.AddSingleton<SolutionRunner>();
    builder.Services.AddSingleton<SolutionResultRenderer>();

    builder.Services.AddSolutionsFor2015();
    builder.Services.AddSolutionsFor2016();
    builder.Services.AddSolutionsFor2017();
    builder.Services.AddSolutionsFor2018();
    builder.Services.AddSolutionsFor2019();
    builder.Services.AddSolutionsFor2020();
    builder.Services.AddSolutionsFor2022();
    builder.Services.AddSolutionsFor2023();
    builder.Services.AddSolutionsFor2024();
    builder.Services.AddSolutionsFor2025();
    builder.Services.AddSolutionsFor2026();

    builder.Services.AddTransient<AdventOfCode.Cli.Commands.RootCommand>();
    builder.Services.AddTransient<SelectCommand>();
    builder.Services.AddTransient<ListCommand>();
    builder.Services.AddTransient<AllCommand>();
    builder.Services.AddTransient<TodayCommand>();
    builder.Services.AddTransient<LastCommand>();

    return builder.Build();
}
