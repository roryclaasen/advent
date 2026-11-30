# Advent of Code agent instructions

C# / .NET 11 solutions to [Advent of Code](https://adventofcode.com).
Each year has a library and an MSTest project. A CLI runs the puzzles. Roslyn source generators add puzzle details and registrations.

## Build, test, lint

`AdventOfCode.slnx` is the solution file. `global.json` pins the .NET 11 SDK and MSTest.Sdk.
Its `test.runner` selects Microsoft.Testing.Platform (MTP).

Run these commands from the repository root:

```powershell
dotnet restore AdventOfCode.slnx
dotnet build AdventOfCode.slnx --configuration Release --no-restore
dotnet test --solution AdventOfCode.slnx --configuration Release --no-restore --no-build
```

For one project, use `dotnet test --project tests\AdventOfCode.Year2024.Tests\AdventOfCode.Year2024.Tests.csproj`.
Roslynator and .NET analyzers run during the build. There is no separate lint command.

Publish with `dotnet publish AdventOfCode.slnx -c Release -r <rid>`.
Configured RIDs are `win-x64`, `win-arm64`, `linux-x64`, and `osx-x64`.
`IsAotCompatible` enables AOT compatibility checks. `tools\Tools.Build.props` enables native publishing through `PublishAot`.

CI restores, builds, and tests once on Ubuntu. Separate jobs then publish `linux-x64`, `win-x64`, and `win-arm64`.
The macOS publish job is commented out in `.github\workflows\dotnet.yml`.

### Filtering tests (.NET 11 / MSTest)

Use `--project` for a test project or `--solution` for the solution.
Pass `--filter` directly, without a `--` separator. MSTest supports this flag on MTP.
Do not use `--filter-method` or `--filter-class`.

Run one test method (all its `[DataRow]` cases):

```powershell
dotnet test --project tests\AdventOfCode.Year2024.Tests\AdventOfCode.Year2024.Tests.csproj --filter "FullyQualifiedName=AdventOfCode.Year2024.Tests.Day1SolutionTests.SolvePart1"
```

Run every test in a class:

```powershell
dotnet test --project tests\AdventOfCode.Year2024.Tests\AdventOfCode.Year2024.Tests.csproj --filter "ClassName=AdventOfCode.Year2024.Tests.Day1SolutionTests"
```

Quote each filter expression. Use `=` for exact matches, `!=` for exclusions, `~` for contains, and `!~` for does not contain.
Values are case-insensitive. They are not `*` wildcard patterns.
For example, `--filter "Name~SolvePart1"` selects names that contain `SolvePart1`.
Combine expressions with `|` (OR), `&` (AND), and parentheses.

After a matching Release build, add `--configuration Release --no-restore --no-build` to avoid rebuilding.
Add `--list-tests` to list matching tests without running them.
For available flags, add `--help` directly to the project command, not `-- --help`.

References: [dotnet test with MTP](https://learn.microsoft.com/dotnet/core/tools/dotnet-test-mtp) and [selective MSTest filtering](https://learn.microsoft.com/dotnet/core/testing/selective-unit-tests).

## Scaffolding new years/days

For a new year or day, use the `new-problem` skill in `.github\skills\new-problem\SKILL.md`.
Read it before creating files or changing the CLI.
The skill runs `scripts\New-AdventDay.ps1`. The script creates projects, puzzle files, and tests.
For a new year, follow the skill to update CLI references, `Program.cs`, and `launchSettings.json` yourself.

## Architecture

- `source\AdventOfCode.Problem` defines `IProblemSolver`, puzzle details, input and answer interfaces, and `[Problem(year, day, name?)]`.
- `source\AdventOfCode.Analyzers` contains two `IIncrementalGenerator`s. Year projects reference it with `OutputItemType="Analyzer" ReferenceOutputAssembly="false"`.
- `ProblemGenerator` adds `IProblemDetails` members to each `[Problem]` class. It also generates `AddSolutionsFor{YYYY}()` to register the solvers.
- `ResourceGenerator` reads `Day*\*.txt` through `<AdditionalFiles>`. It generates ordinary properties in partial classes, with the matching input or answer interfaces.
- `source\AdventOfCode.Year{YYYY}` contains the solvers. `<IsYearSolver>true</IsYearSolver>` enables shared references and text inputs through `source\Source.Build.props`.
- `source\AdventOfCode.Shared` contains helpers shared across years. Reuse these helpers instead of adding copies.
- `tools\AdventOfCode.Cli` uses `System.CommandLine`. `SolutionFinder` finds solvers and `SolutionRunner` runs them. `Program.cs` registers each year.
- `tests\AdventOfCode.Year{YYYY}.Tests` contains sample tests. `SolverBaseTests<TSolver>` creates a solver in `[TestInitialize]`. Use `[DataRow]` for sample inputs and answers.

Keep solver classes `public partial class Day{N}Solution : IProblemSolver` with `[Problem(YYYY, N, "Name")]`.
Keep `Input.txt`, `Expected1.txt`, and `Expected2.txt` in the matching `DayN` folder.
The generators embed these files at build time. They are not runtime files.

The CLI commands are `select`, `list`, `all`, `today`, and `last`.
Use `last --year 2024` for the latest implemented day in that year.
For a specific day, run:

```powershell
dotnet run --project tools\AdventOfCode.Cli -- select --year 2024 --day 1
```

## Conventions

Start each `.cs` file with the header from `.editorconfig`:

```csharp
// Copyright (c) Rory Claasen. All rights reserved.
// Licensed under the MIT license. See LICENSE in the project root for license information.
```

- Use file-scoped namespaces. Put `using` directives inside the namespace.
- Use four spaces, or two for `*.{json,yml,slnx,csproj,props,targets,config}`. Use CRLF and a final newline.
- Preserve trailing whitespace in `*.txt` files. Keep puzzle inputs without a trailing newline, as the scaffolder writes them.
- Add package versions in `Directory.Packages.props`. Add `<PackageReference Include="X" />` without a version in the project.
- The default target is `net11.0`, with `Nullable=enable` and `IsAotCompatible=true`. Keep year libraries safe for trimming and AOT.
- `AdventOfCode.Problem` and `AdventOfCode.Analyzers` target `netstandard2.0` and set `IsAotCompatible=false`.
- `InvariantGlobalization=true` applies to the CLI and tests. Puzzle parsing does not need explicit culture arguments.
- `Source.Build.props` grants internal access to `$(AssemblyName).Tests`. Tests run in parallel at method scope through `tests\MSTestSettings.cs`.

## Git workflow

Do not run `git commit` or `git push` unless the user explicitly requests that action.
A request to edit files or create a pull request does not authorize a commit.
Leave changes uncommitted until the user asks.
