---
title: "AngbandOS Chronology"
slug: angbandos-chronology
last_updated: 2026-12-16
excerpt: "How a Cthangband fork became a browser-playable project with a separate rules engine and configurable game content."
featured_image: ../../../Images/wiki-angbandos-chronology-featured.png
featured_alt: "Three archival notebooks stacked in sequence"
---

# AngbandOS Chronology

From a Windows port to a shared rules engine, AngbandOS has grown through a series of migrations rather than a single rewrite. The dates below identify what the public record shows. A commit is evidence of work in the repository, not necessarily the day it reached players.

## 2018: Dean Anderson’s C# conversion

AngbandOS traces its code to Cthangband, not directly to vanilla Angband. On August 14, 2018, Dean Anderson announced Cthangband 6.0, his rewrite of the game from C to C# and its first fully .NET version. He used Windows Presentation Foundation (WPF) for the display, so that version ran on Windows. The C# core and WPF client carried forward into the source that Marc Johnston later refactored as AngbandOS. [1], [2], [14]

## 2022: From CSV files to game definitions

One of the first large migrations began with the inherited CSV files: spreadsheets in text form that described game content. Scaffolding generated C# definitions from that data so existing items, tiles, vaults, and other content could be carried into the new structure without being retyped. The October 2022 fixed-artifact commit records that all original CSV files had been scaffolded. This was a data migration, distinct from the later scaffolder that describes editor fields. [3]

## 2022–2023: A shared engine and a Web client

By November 2022 the repository used the AngbandOS name. A December commit shows work on the Web home screen for mobile browsers, and the February 2023 README describes a shared game core with separate Web and Windows clients. Separating what the game does from how it is displayed let the project add interfaces without duplicating the game rules. These records do not establish the Web client’s first public day. [4], [5], [6]

## 2023–2026: Web chat

Chat was already part of the browser project by January 2023, when a commit fixed how chat dates were shown. In November 2026, backscroll was updated to load the previous 50 messages, excluding deleted ones, when a reader requests more. Chat is a browser service for players to talk to each other; sending a message is not an in-game command. [7], [8]

## 2025: The expression parser and calculator

In January 2025, work separated a parser that reads arithmetic expressions from a developer calculator that evaluates them with sample values. This lets a designer express a rule in terms of game values rather than embedding its arithmetic directly in each feature. By May 2026, several monster attacks were using expressions that could refer to a creature’s health or level. The calculator is a desktop development tool, not a feature announced for the public browser game. [9], [10], [11]

## 2025–2026: GamePacks and serialized configurations

A GamePack is a set of rules and content. A compiled C# GamePack can build the definitions the engine needs, including named scripts and game objects. A serialized configuration is a representation of those settings, such as JSON, that can be sent to the browser or stored separately. For example, the default Web endpoint builds the Cthangband GamePack and sends its configuration as JSON. The checked endpoint does not yet serve arbitrary saved configurations by ID. Scripts moved into the pack in 2025, and the December 2026 race work continued separating content from the engine. [12], [13], [14], [44]

## 2026: Save and restore

Cthangband used .NET’s BinaryFormatter to write and read saved objects. AngbandOS replaced that approach with explicit game-state records. The new system assigns IDs to saved objects and writes references by ID so that, after restore, two parts of the game that pointed to the same monster or item still point to the same object. A December fix for restoring a selected target illustrates why restoring objects and resolving their references are separate steps. The Wiki’s same-build tests verified a save and resume; they did not establish that old Cthangband saves can be imported. [15], [16], [17], [18], [19]

## 2026: Replays and desktop clients

The June 2026 project update described recording a starting seed and time-stamped keystrokes for replay. A replay can run through actions in sequence; a save restores the game to a particular state. GitHub dates v1.0.0 to June 17, while a June 22 commit still described Web replay as work in progress. That summer also brought an early working Avalonia desktop client and Windows and Linux build profiles. A tagged release or a build profile is not evidence that every client and feature shipped. [14], [20], [21], [22], [23], [24]

## 2026: The Game Designer

The Game Designer turns descriptions of the game’s configurable fields into an editor. A scaffolding tool reads annotations on C# types and produces metadata about fields, collections, and references. The Angular editor combines that metadata with configuration JSON to build its navigation tree and show the appropriate controls. Late-2026 property-editor work marks progress toward letting people design games without programming; it does not establish a complete public workflow for authoring and publishing a GamePack. [6], [25], [26], [27]

## 2026: Rebuilding the Wiki

The new Wiki began by inventorying the old articles, cross-referencing them against the new table of contents, and checking gameplay claims against the relevant game. The editorial split matters: Getting Started and the Angband Catalog draw from vanilla Angband, while the Web and Game Reference sections document AngbandOS. In December, the shared WordPress layout and the illustrated Getting Started and History chapters took shape on QA. The article text and illustration masters are kept on GitHub alongside the research. [28], [29], [30]

## December 16, 2026: Repository size and complexity

The pinned dev snapshot has 4,132 reachable commits, including inherited history and merges. Of those, 4,110 are after the March 17, 2022 Cthangband baseline used in this comparison. The numbers are a dated snapshot of the branch, not a count of commits by any one developer. [2], [31], [43]

The three codebases tell different stories. AngbandOS has about 208,000 measured code lines in the C# comparison, up from about 112,000 in the inherited Cthangband snapshot; vanilla Angband 4.2.6 has about 177,000 in its C sources and headers. More than half of the measured AngbandOS lines are in the Cthangband GamePack. By the 90th-percentile branch-complexity measure, the estimates are 19 for inherited Cthangband, 17 for vanilla Angband, and 3 for AngbandOS, or 5 when the GamePack is excluded. This compares source structure, not game difficulty, performance, or maintenance effort. [2], [31], [32], [43]

The snapshot contains 9,753 C# class declarations outside test projects, of which 7,772 are in the GamePack, and 22 solution projects, including tests and one SQL schema project. It has four play interfaces in source: the public browser client, Windows WPF, Avalonia desktop, and a .NET console client. The README describes Windows, Linux, and macOS compatibility for the Web architecture; tracked Avalonia profiles target Windows and Linux. Those targets do not mean all four clients have public downloads or were tested on every platform. There are three storage families in the source: SQL Server, which Web selects; an incomplete MySQL implementation; and filesystem storage used for configuration and desktop replays. [22], [24], [33], [34], [35], [36], [37], [38], [39], [40], [43]

## Future directions: TBD

Future announcements may cover a 3D world renderer, voice, expanded sound effects and music, and AI integration. Dates, scope, and client support are to be determined. This is not a first introduction of all audio: the Web client already has a sound-effect path, and the Windows WPF client has a sound and music mixer. In the checked browser play code, the music callback does not start playback. [41], [42], [45]

## Related Articles

- [The Vision for AngbandOS](the-vision-for-angbandos.md)
- [Origins of Angband](origins-of-angband.md)
- [Credits](credits.md)

## References

1. [Dean Anderson’s Cthangband 6.0 announcement](https://angband.live/forums/forum/angband/variants/8762-announce-cthangband-6-0-20th-anniversary-edition-released)
2. [Inherited Cthangband source and README](https://github.com/marcjohnston/AngbandOS/tree/b019c12e4e88b9b08ce87d366ac8e82ee014243b)
3. [Fixed artifacts and CSV scaffolding](https://github.com/marcjohnston/AngbandOS/commit/4194432caa2364025dfe5f9d5efd57f55dc7876c)
4. [AngbandOS name in the November 2022 README](https://github.com/marcjohnston/AngbandOS/blob/e7ed6f68bbe5fd7f0dd9eaca83870eee74cd2683/README.md)
5. [December 2022 mobile web work](https://github.com/marcjohnston/AngbandOS/commit/e4145844baebcd3bbe9defcb9e3a6ed20ce80133)
6. [February 2023 description of the core and clients](https://github.com/marcjohnston/AngbandOS/blob/80baf53dba0476e570a455dca249b0d8960b0f2c/README.md)
7. [January 2023 chat date fix](https://github.com/marcjohnston/AngbandOS/commit/84dbb5366f022dc52519cfeb6e844639284e990d)
8. [November 2026 Web chat history pagination](https://github.com/marcjohnston/AngbandOS/commit/1a9d84d2b4ebf3bccf9bf179f0c62fa064e25b3f)
9. [January 2025 expression parser](https://github.com/marcjohnston/AngbandOS/commit/fc8b7de51c421b88b8883838a2ce0fdf99634ae4)
10. [Expression evaluation and identifier values in the desktop test tool](https://github.com/marcjohnston/AngbandOS/commit/0b247d9cd1adeca2fc412c70ebeaf5bc5f3bdd3e)
11. [Expression-backed monster attacks](https://github.com/marcjohnston/AngbandOS/commit/cf7bece7656b6cb8a557f9628ee762024506568b)
12. [Render-message scripts moved into the GamePack](https://github.com/marcjohnston/AngbandOS/commit/0ef8e342710eee0c66c1c49e107230f4abdef790)
13. [Default configuration endpoint](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Web/Controllers/GamesController.cs)
14. [AngbandOS developer project discussion, June 2026](https://angband.live/forums/forum/angband/development/258099-angbandos)
15. [Original Cthangband BinaryFormatter save helpers](https://github.com/marcjohnston/AngbandOS/blob/b019c12e4e88b9b08ce87d366ac8e82ee014243b/Cthangband/Program.cs#L42-L105)
16. [April 2026 save-state serialization change](https://github.com/marcjohnston/AngbandOS/commit/22098f1f1e7f6bd068b575e3c4bc6f9a4975ffec)
17. [GameStateBag save writer](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Core/GameStateBag/SaveGameState.cs)
18. [Restore fix for a targeted monster or location](https://github.com/marcjohnston/AngbandOS/commit/1302bea3448a634b0577602f0414cb694cbcde21)
19. [Same-build save and restore verification](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/wiki/research/reports/implementation-verification-39.md)
20. [AngbandOS v1.0.0 GitHub release](https://github.com/marcjohnston/AngbandOS/releases/tag/v1.0.0)
21. [June 2026 Web replay work in progress](https://github.com/marcjohnston/AngbandOS/commit/c8d36183b3c9dad1ee2eab5c109bb6544d95a9a1)
22. [Replay file reader and writer](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.PersistentStorage.FileSystem/ReplayPersistentStorageDriver.cs)
23. [Early Avalonia client milestone](https://github.com/marcjohnston/AngbandOS/commit/54bea488c0eeb7cb58673735810c5fd8e74b0ff1)
24. [Windows and Linux publish profiles](https://github.com/marcjohnston/AngbandOS/tree/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Avalonia/Properties/PublishProfiles)
25. [Annotation-based metadata scaffolder](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Core.Interface.Metadata.Scaffolding/Program.cs)
26. [Angular Game Designer implementation](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Web/ClientApp/src/app/game-designer/game-designer.component.ts)
27. [December 2026 Game Designer property component work](https://github.com/marcjohnston/AngbandOS/commit/9d4499b54b8af85fa5feb403c49a97b1880a8671)
28. [December 2026 inventory of the original Wiki](https://github.com/marcjohnston/AngbandOS/commit/1b50571b84f911dd12b01b578bdbde538dc72665)
29. [Wiki research verification closeout](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/wiki/research/reports/implementation-verification-closeout.md)
30. [Illustrated History articles and source artwork](https://github.com/marcjohnston/AngbandOS/commit/5df39cef859b7a77c616213b5b79356eb0d17cf9)
31. [Pinned AngbandOS dev history](https://github.com/marcjohnston/AngbandOS/commits/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/)
32. [Pinned vanilla Angband 4.2.6 source](https://github.com/angband/angband/tree/f3082213b73f3e463e3d0d60bff4b00462beae6e)
33. [Solution and project inventory](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.sln)
34. [Web storage registration](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Web/Program.cs)
35. [SQL Server provider configuration](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.SqlPersistentStorage/AngbandOSSqlContext.cs)
36. [Incomplete MySQL provider](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.PersistentStorage.MySql/MySqlWebPersistentStorage.cs)
37. [File storage for game configuration](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.PersistentStorage.FileSystem/FileSystemGameConfigurationPersistentStorage.cs)
38. [Text console game entry point](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Console/Program.cs)
39. [Windows WPF client target](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.WpfNet6/AngbandOS.WpfNet6.csproj)
40. [Project README and documented web platform scope](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/README.md)
41. [Existing Web sound effects and music callback](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Web/ClientApp/src/app/play/play.component.ts)
42. [WPF sound and music mixer](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.WpfNet6/Mixer.cs)
43. [Repository census methodology and counts](https://github.com/marcjohnston/AngbandOS/blob/dev/wiki/research/reports/angbandos-chronology-code-census-2026-12-16.md)
44. [December 2026 configurable-race definitions](https://github.com/marcjohnston/AngbandOS/commit/af5822e0ecb781e95af3b284d41f683cc0e111c7)
45. [Configuring the client that draws the Web console](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Web/ClientApp/src/app/modules/html-console/html-console.module.ts)

[1]: https://angband.live/forums/forum/angband/variants/8762-announce-cthangband-6-0-20th-anniversary-edition-released
[2]: https://github.com/marcjohnston/AngbandOS/tree/b019c12e4e88b9b08ce87d366ac8e82ee014243b
[3]: https://github.com/marcjohnston/AngbandOS/commit/4194432caa2364025dfe5f9d5efd57f55dc7876c
[4]: https://github.com/marcjohnston/AngbandOS/blob/e7ed6f68bbe5fd7f0dd9eaca83870eee74cd2683/README.md
[5]: https://github.com/marcjohnston/AngbandOS/commit/e4145844baebcd3bbe9defcb9e3a6ed20ce80133
[6]: https://github.com/marcjohnston/AngbandOS/blob/80baf53dba0476e570a455dca249b0d8960b0f2c/README.md
[7]: https://github.com/marcjohnston/AngbandOS/commit/84dbb5366f022dc52519cfeb6e844639284e990d
[8]: https://github.com/marcjohnston/AngbandOS/commit/1a9d84d2b4ebf3bccf9bf179f0c62fa064e25b3f
[9]: https://github.com/marcjohnston/AngbandOS/commit/fc8b7de51c421b88b8883838a2ce0fdf99634ae4
[10]: https://github.com/marcjohnston/AngbandOS/commit/0b247d9cd1adeca2fc412c70ebeaf5bc5f3bdd3e
[11]: https://github.com/marcjohnston/AngbandOS/commit/cf7bece7656b6cb8a557f9628ee762024506568b
[12]: https://github.com/marcjohnston/AngbandOS/commit/0ef8e342710eee0c66c1c49e107230f4abdef790
[13]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Web/Controllers/GamesController.cs
[14]: https://angband.live/forums/forum/angband/development/258099-angbandos
[15]: https://github.com/marcjohnston/AngbandOS/blob/b019c12e4e88b9b08ce87d366ac8e82ee014243b/Cthangband/Program.cs#L42-L105
[16]: https://github.com/marcjohnston/AngbandOS/commit/22098f1f1e7f6bd068b575e3c4bc6f9a4975ffec
[17]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Core/GameStateBag/SaveGameState.cs
[18]: https://github.com/marcjohnston/AngbandOS/commit/1302bea3448a634b0577602f0414cb694cbcde21
[19]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/wiki/research/reports/implementation-verification-39.md
[20]: https://github.com/marcjohnston/AngbandOS/releases/tag/v1.0.0
[21]: https://github.com/marcjohnston/AngbandOS/commit/c8d36183b3c9dad1ee2eab5c109bb6544d95a9a1
[22]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.PersistentStorage.FileSystem/ReplayPersistentStorageDriver.cs
[23]: https://github.com/marcjohnston/AngbandOS/commit/54bea488c0eeb7cb58673735810c5fd8e74b0ff1
[24]: https://github.com/marcjohnston/AngbandOS/tree/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Avalonia/Properties/PublishProfiles
[25]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Core.Interface.Metadata.Scaffolding/Program.cs
[26]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Web/ClientApp/src/app/game-designer/game-designer.component.ts
[27]: https://github.com/marcjohnston/AngbandOS/commit/9d4499b54b8af85fa5feb403c49a97b1880a8671
[28]: https://github.com/marcjohnston/AngbandOS/commit/1b50571b84f911dd12b01b578bdbde538dc72665
[29]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/wiki/research/reports/implementation-verification-closeout.md
[30]: https://github.com/marcjohnston/AngbandOS/commit/5df39cef859b7a77c616213b5b79356eb0d17cf9
[31]: https://github.com/marcjohnston/AngbandOS/commits/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/
[32]: https://github.com/angband/angband/tree/f3082213b73f3e463e3d0d60bff4b00462beae6e
[33]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.sln
[34]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Web/Program.cs
[35]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.SqlPersistentStorage/AngbandOSSqlContext.cs
[36]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.PersistentStorage.MySql/MySqlWebPersistentStorage.cs
[37]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.PersistentStorage.FileSystem/FileSystemGameConfigurationPersistentStorage.cs
[38]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Console/Program.cs
[39]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.WpfNet6/AngbandOS.WpfNet6.csproj
[40]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/README.md
[41]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Web/ClientApp/src/app/play/play.component.ts
[42]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.WpfNet6/Mixer.cs
[43]: https://github.com/marcjohnston/AngbandOS/blob/dev/wiki/research/reports/angbandos-chronology-code-census-2026-12-16.md
[44]: https://github.com/marcjohnston/AngbandOS/commit/af5822e0ecb781e95af3b284d41f683cc0e111c7
[45]: https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Web/ClientApp/src/app/modules/html-console/html-console.module.ts

Last updated: December 16, 2026
