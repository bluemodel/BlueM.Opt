# BlueM.Opt

Simulation-based optimization framework (VB.NET, some C#), .NET 10 (`net10.0-windows`, WinForms), x64.
Wiki: https://wiki.bluemodel.org/index.php/BlueM.Opt

## Build, test, benchmark

```powershell
dotnet build BlueM.Opt.slnx
dotnet test --project BlueM.Opt\Tests\BlueM.Opt.Tests\BlueM.Opt.Tests.vbproj
dotnet run --project BlueM.Opt\Tests\BlueM.Opt.Benchmarks -c Release -- -b all -o benchmark_results
```

- Tests: MSTest 4 on Microsoft.Testing.Platform (`global.json`). Filter with `--filter "FullyQualifiedName~<name>"`.
- Benchmarks (`BlueM.Opt\Tests\BlueM.Opt.Benchmarks`, console program; `-h` for help):
  - `-b so|mo|all`: single-objective, multi-objective or both
  - `-s <seeds>`, `-g <generations>`: override the defaults (30 seeds / 150 generations single-objective, 50 / 100 multi-objective)
  - `-o <folder>`: where the CSV files go
- Results are reproducible per seed, and identical between Debug and Release. Variants are compared by comparing the CSV files of two runs, with a Mann-Whitney test where differences are small.
- Benchmark problems: own single-objective problems (optima on or near bounds, parameter relationships), plus test problems from `BlueM.Opt.Apps\Testproblems`. Start values are overwritten where the Apps problem uses clock-seeded random start values.

## Structure

- `BlueM.Opt\Algos\ES\PES.vb`: the PES algorithm (Parametric Evolution Strategy). `ESController.vb` drives it; Pareto sorting is in `Functions.vb`.
- `BlueM.Opt\Common`: problem, parameters, settings (`Settings\Settings_PES.vb`), individuals, log.
- `BlueM.Opt\Apps\Testproblems`: test problems (ZDT1-4, Beale, Schwefel24, Sinus, Ackley, G01, ...).
- `BlueM.Opt\Tests\BlueM.Opt.Tests`: unit tests (`TestPES.vb`, `TestSettings.vb`, `TestProblem.vb`, ...).
- `BlueM.Opt\Main\CHANGELOG.md`: release notes (UTF-8 with BOM).
- `BlueM.Wave`: separate component in the same repository; leave it alone unless asked.

## Conventions

- CRLF line endings, UTF-8; keep a file's existing BOM (see `.editorconfig`).
- New comments and names in English. Existing code is mostly German; don't translate it unless asked.
- Every behaviour change gets a `CHANGELOG.md` entry in the current version section (NEW / CHANGED / FIXED / API-CHANGES), with the GitHub issue number if there is one (e.g. `#170`).
- Add or adjust unit tests for every fix. Private PES members are tested via reflection (see existing tests).
- Don't commit or push; the user commits. Suggest a commit message instead (subject at most 72 characters).
- If unsure about intent or design, ask instead of assuming, and say where the uncertainty lies.
- Changes to the search behaviour of PES are checked with the benchmarks before and after.
