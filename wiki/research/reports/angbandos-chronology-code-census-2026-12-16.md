# AngbandOS Chronology: source census, December 16, 2026

Snapshot taken December 16, 2026, Eastern time, before the chronology update. These are repository measurements, not a build test, a measure of game complexity, or a claim about the production deployment.

## Pinned source comparisons

| Source | Source files | Non-blank, non-comment lines | C# class declarations | Functions / methods detected | Median cyclomatic complexity | 90th percentile | Above 10 |
|---|---:|---:|---:|---:|---:|---:|---:|
| [Cthangband inherited snapshot](https://github.com/marcjohnston/AngbandOS/tree/b019c12e4e88b9b08ce87d366ac8e82ee014243b) | 644 | 111,529 | 623 | 2,617 | 2 | 19 | 461 |
| [Vanilla Angband 4.2.6](https://github.com/angband/angband/tree/f3082213b73f3e463e3d0d60bff4b00462beae6e) | 493 | 177,206 | Not applicable (C) | 5,761 | 3 | 17 | 1,000 |
| [AngbandOS dev](https://github.com/marcjohnston/AngbandOS/tree/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341) | 9,854 | 207,511 | 9,753 | 10,306 | 1 | 3 | 278 |
| AngbandOS without the Cthangband GamePack project | 2,084 | 99,318 | 1,981 | 6,612 | 1 | 5 | 278 |
| Cthangband GamePack project within AngbandOS | 7,770 | 108,193 | 7,772 | 3,694 | 1 | 1 | 0 |

- For the two C# repositories, include checked-in `.cs` files and exclude directory components `bin`, `obj`, `packages`, `node_modules`, components containing `UnitTests` or `ControllerTests`, and components ending in `.Tests` (all case-insensitive). Keep checked-in data definitions and real source in the included projects, even if scaffolded. For native Angband, include `.c` and `.h` in `src/`, excluding paths whose directory components contain `test`. The figures do not count Angular/TypeScript, markup, assets, external libraries, or runtime-generated dungeons and data.
- Lizard 1.26.1: analyze each file with `lizard.analyze_file.analyze_source_code(path, text)`, reading UTF-8 with BOM stripped and replacement for undecodable bytes. Sum per-file `nloc`; aggregate `cyclomatic_complexity` from each detected function. Use the middle value (or average of the two middle values) for median and the value at rank `ceil(0.90 × number of functions)` for the 90th percentile. Cyclomatic complexity estimates decision paths; short configuration getters and differences between the languages affect the distributions.
- C# class counts use tree-sitter 0.27.0 with tree-sitter-c-sharp 0.25.0. Count every parsed `class_declaration` node across the included files. This includes nested classes and counts partial declarations separately; it is not a count of unique compiled types. Structs, records and interfaces are not included.
- The GamePack subtotal is the included `.cs` files under `AngbandOS.GamePacks.Cthangband/`. Recomputing the distribution outside that project reduces the effect of thousands of mostly declarative files.

## Commit count, projects, clients, and storage

Using full history, not a shallow clone:

```sh
git rev-list --count fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341
# 4132
git rev-list --count b019c12e4e88b9b08ce87d366ac8e82ee014243b..fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341
# 4110
```

The first count includes inherited commits and merges. The second excludes commits reachable from the explicitly selected inherited snapshot; it is not an author count. See the [pinned solution](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.sln) for the 21 C# projects and one SQL schema project, excluding three solution folders. The four play interfaces in source are Web, WPF, Avalonia and Console. The browser client is the public interface named in the README. WPF targets Windows. Tracked Avalonia build profiles cover Windows x64 and Linux x64. The README lists Windows, Linux and macOS for its Web architecture; this census did not run the full matrix or find public release binaries for all clients.

The Web startup selects the SQL Server storage implementation. The source has a separate MySQL implementation with unimplemented methods, and filesystem classes for game configuration and replay. These are three storage families in source, not three interchangeable deployments. Configuration JSON and playback files are not substitutes for saved game-state records.

## Source of published figures

The [article](../../articles/history-of-angband/angbandos-chronology.md) uses these point-in-time counts. A later commit, a new branch, or different source exclusions will give different totals.
