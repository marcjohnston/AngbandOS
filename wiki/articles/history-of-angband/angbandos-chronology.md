---
title: "AngbandOS Chronology"
slug: angbandos-chronology
last_updated: 2026-12-18
excerpt: "How a Cthangband fork became a browser-playable project with a separate rules engine and configurable game content."
featured_image: ../../../Images/wiki-angbandos-chronology-featured.png
featured_alt: "Three archival notebooks stacked in sequence"
---

# AngbandOS Chronology

From a Windows port to a shared rules engine, AngbandOS has grown through a series of migrations rather than a single rewrite. Dates use the month of the earliest reachable commit verified for each milestone, not a release date. Early scaffolding and later working versions are called out separately. The repository census is a snapshot, not a feature.

## February 2022: The Inherited C# and WPF Code

AngbandOS traces its code to Cthangband, not directly to vanilla Angband. The first repository commit imports an already-existing C# and WPF codebase. Dean Anderson had announced Cthangband 6.0, his rewrite from C to C#, in August 2018. The import dates the inherited code in this repository, not the start of Anderson’s conversion. He used Windows Presentation Foundation (WPF) for the display, so that version ran on Windows. The C# core and WPF client carried forward into the source that Iggy Hunter later refactored as AngbandOS. [1], [2], [14], [72]

## August 2022: From CSV Files to Game Definitions

The first verified migration from inherited CSV data generated C# definitions for base item types. Scaffolding generated C# definitions from that data so existing items, tiles, vaults, and other content could be carried into the new structure without being retyped. The October 2022 fixed-artifact commit records that all original CSV files had been scaffolded. This was a data migration, distinct from the later scaffolder that describes editor fields. [3], [73]

## October 2022: A Shared Engine and a Web Client

The server merge introduced the Web client and shared game server in the tracked history. The AngbandOS name also appears in the November README. A December commit shows work on the Web home screen for mobile browsers, and the February 2023 README describes a shared game core with separate Web and Windows clients. Separating what the game does from how it is displayed let the project add interfaces without duplicating the game rules. These records do not establish the Web client’s first public day. [4], [5], [6], [46]

## October 2022: Watch Mode

The server merge introduced both the browser Watch client and its spectator connection. Its notes record spectator mode working. Watch Mode lets a browser visitor select a running game and see its live display without taking over the player’s controls. The spectator connects separately and receives updates from the game already in progress. A March 2026 change added refresh and resizing for the spectator window. This is live viewing, not a recording or a way to start watching from turn one. [46], [47], [48], [49], [86]

## October 2022: Web Chat

The same server merge included the browser chat component and a dedicated chat hub. A January 2023 commit fixed how chat dates were shown. In November 2026, backscroll was updated to load the previous 50 messages, excluding deleted ones, when a reader requests more. Chat is a browser service for players to talk to each other; sending a message is not an in-game command. [7], [8], [85]

## February 2023: MySQL Persistence Drivers

A MySQL storage driver was added alongside the existing SQL Server route. This was an experiment in making persistent storage interchangeable, not a switch that lasted: the Web service later went back to SQL Server after trouble saving large game states through MySQL. [89], [34], [36]

## February 2023: The First Game Designer Commit

The first commit added a Game Designer route and configuration groundwork. The browser page was still a placeholder; a November 2023 commit shows an editor in progress. By October 2024 it could fetch the default game configuration from the server. [74], [84], [76]

## July 2023: Pop-Out Game Messages

The browser gained a separate window for the game’s message log. Keeping the log in its own window let players read what happened without covering the dungeon display. This was the game’s record of events, not the chat players use to talk to one another. The first window and the follow-up that filled it with game messages were committed in the same month. [90], [91]

## January 2024: GamePacks

The first Cthangband GamePack project was committed in January 2024. A GamePack is a set of rules and content. A compiled C# GamePack can build the definitions the engine needs, including named scripts and game objects. A serialized configuration is a representation of those settings, such as JSON, that can be sent to the browser or stored separately. For example, the default Web endpoint builds the Cthangband GamePack and sends its configuration as JSON. The checked endpoint does not yet serve arbitrary saved configurations by ID. Scripts moved into the pack in 2025, and the December 2026 race work continued separating content from the engine. [12], [13], [14], [44], [75], [76]

## March 2024: Widgets for the Game Display

The interface began drawing status values through small widgets backed by separate game properties and formatters. Gold was an early example: the game tracked the value while the widget decided how to display it. Health and mana widgets followed in the same month, moving more of the status display away from hand-written redraw code. [92]

## May 2024: The Expression Parser

The earliest verified parser commit added `ParseRoll` and used parsed roll expressions for starting gold. In June 2024, item activation recharge times were moved to the same approach: the configuration supplies the roll, and the engine evaluates it. The standalone, more general expression parser followed in January 2025. By May 2026, monster attacks could use expressions that refer to a creature’s health or level. [93], [94], [9], [11]

## October 2024: A Draft of the Web Game Designer

The Web editor advanced from its early route and prototype to a draft that requested the default configuration from the game server. That let developers work with real game definitions in the browser. It was a development milestone, not an announcement that players could publish their own GamePacks. [95], [76]

## November 2024: Replay Mode

The first recording and replay code was committed in November 2024. Seed recording and persisted replays followed, and the same month a commit reported the mode fully working. Replay is a separate engineering problem from loading a save. A save puts the game back at one point; a replay starts the engine from the recorded random seed and feeds it timestamped keystrokes in order. The engine checks the expected random-sequence seed at each replayed input so that it can detect a run that has drifted from the original. That is what lets the game reconstruct a recorded run rather than merely play a video of it. A March rework, the June Web integration, and the later separation of viewing from recovery show the work involved in turning that input log into a usable feature. [14], [21], [22], [51], [52], [53], [60], [77], [78], [80]

The Web code retains the recording link with an existing saved game and also with a finished game that ends in death. The player can watch their retained recording through the end of its inputs. Recover is a separate action: it runs an eligible recording and writes a fresh save with a new game ID rather than overwriting the old one. This is not a public archive of everyone’s finished games. The Web replay service currently selects the default configuration instead of looking up the original one, so compatibility with different GamePacks or builds is not established. [54], [55], [56], [62], [63], [64]

This is not a built-in feature documented for vanilla Angband 4.2.6. It is not unique among all roguelikes, though: Brogue offers recording playback, and Dungeon Crawl Stone Soup can play back terminal recordings of online games. AngbandOS’s particular combination is input-driven reconstruction that can also produce a fresh recoverable save, alongside a separate live Watch Mode. [55], [57], [58], [59]

## February 2025: Vault Layouts Added to GamePacks

The Cthangband GamePack gained the vault layouts that had been built into the core. Vaults are predesigned dungeon rooms; moving their definitions meant a GamePack could supply its own room layouts while the shared engine continued to place and run them. [96]

## December 2025: Angular Upgrades

The Web client’s Angular upgrade advanced through several major versions in one month, with Angular 21 working in the repository by the end of the sequence. This was a browser-client framework upgrade, separate from changes to the game’s rules. [97]

## March 2026: Rebuilding Save and Restore

The first GameStateBag commit began the new save-and-restore format in March 2026. Replacing Cthangband’s use of .NET’s BinaryFormatter was a rebuild of how the running game is represented on disk. It was not enough to save the character sheet: the game also had to put the dungeon, the character’s position, and the relationships between objects back together. The new system writes explicit records and gives saved objects IDs. On restore, references to the same object resolve to one restored instance, even if the reference is read before the object’s own record. Otherwise, for example, a selected target could point to a different object than the monster on the map. The April serialization changes and the November selected-target fix show how this work extended beyond swapping out a file format. [15], [16], [17], [18], [50], [79]

The verification effort went beyond checking that a save file opened. In two same-build tests, a new game server restored the character and matched all eight flags on each of 24,948 initialized tiles. A third run also verified the character’s name, position, dungeon depth, and health, then continued play and saved again. These checks establish that a live game can be saved and resumed in the tested build; they do not establish compatibility with old Cthangband saves or across AngbandOS versions. [61]

## June 2026: The Avalonia Desktop Client

The first Avalonia desktop project landed in June 2026, followed that month by a commit reporting its first working version. It gave AngbandOS another desktop interface alongside the original Windows WPF client. Avalonia handles the window, character display, and input while the shared game engine runs the dungeon. June publish profiles and the v1.0.0 release notes identify Windows x64 and Linux x64 as Avalonia targets. The records do not establish a tested macOS release. [20], [23], [65], [66], [67]

The desktop client starts an existing local save when one is available. If there is no save but a local recording exists, it can reconstruct the run through Replay Mode; otherwise it starts a new game. This uses files on the computer, separate from the browser service’s replay and recovery lists. [55], [67]

## June 2026: Web Replay and Recovery

The first dedicated Web recovery run context was committed in June 2026. A later commit that month marked replay viewing and recovery working together in the Web client. Viewing plays the retained recording; recovery uses it to create a new save. The earlier March Web replay rework was a playback milestone, not the first replay implementation. [51], [55], [88], [80]

## October 2026: C# Annotations Drive the Game Designer

The first property annotations and first working annotation-based metadata generator were both committed in October 2026. Today the Game Designer gets its field definitions from annotations attached to the C# configuration properties, rather than maintaining a separate list of fields in the browser. A collection annotation describes a group of records. A property annotation can supply a data type, readable title, and description. Other annotations describe categories, named members of grouped values, and references to other collections. For example, a race’s internal MeleeToHit property is labeled “Melee To-Hit” and described as a bonus or penalty to melee accuracy. Its racial power list also gives individual names and descriptions to fields such as Required Level and Short Title. [25], [68], [71], [81], [82]

A scaffolding tool reflects over those properties, validates details such as the type description and reference targets, and generates C# metadata. The Web server sends that metadata as JSON, separate from the JSON containing the actual game settings. The Angular editor combines the two to build its navigation tree and display the controls for the selected item. That lets developers change a field description at the source and regenerate the metadata instead of editing each form by hand. It does not mean the full public workflow for authoring and publishing a GamePack is complete. [25], [26], [27], [69], [70], [71]

## December 2026: Rebuilding the Wiki

The first commit for the rebuilt Wiki set out its architecture in December 2026. The rebuild inventoried the old articles, cross-referencing them against the new table of contents, and checking gameplay claims against the relevant game. The editorial split matters: Getting Started draws from vanilla Angband, the Catalog starts from the vanilla baseline for the enhanced default configuration, while the Web and Game Reference sections document AngbandOS. In December, the shared WordPress layout and the illustrated Getting Started and History chapters took shape on QA. The article text and illustration masters are kept on GitHub alongside the research. [28], [29], [30], [83]

## December 2026: Wiki Updates

- [A 3D Illustration Prototype for the Wiki](https://angbandos.skarstech.com/wiki-qa/a-3d-illustration-prototype-for-the-wiki/): A standalone illustration prototype, not installed on the Wiki and not part of the game.
- [Building the Wiki From Sources](https://angbandos.skarstech.com/wiki-qa/building-the-wiki-from-sources/): How source checks, illustrated chapters, and the development timeline fit together.

## December 2026: Repository Size and Complexity

The pinned dev snapshot has 4,132 reachable commits, including inherited history and merges. Of those, 4,110 are after the March 2022 Cthangband baseline used in this comparison. The numbers are a dated snapshot of the branch, not a count of commits by any one developer. [2], [31], [43]

The three codebases tell different stories. AngbandOS has about 208,000 measured code lines in the C# comparison, up from about 112,000 in the inherited Cthangband snapshot; vanilla Angband 4.2.6 has about 177,000 in its C sources and headers. More than half of the measured AngbandOS lines are in the Cthangband GamePack. By the 90th-percentile branch-complexity measure, the estimates are 19 for inherited Cthangband, 17 for vanilla Angband, and 3 for AngbandOS, or 5 when the GamePack is excluded. This compares source structure, not game difficulty, performance, or maintenance effort. [2], [31], [32], [43]

The snapshot contains 9,753 C# class declarations outside test projects, of which 7,772 are in the GamePack, and 22 solution projects, including tests and one SQL schema project. It has four play interfaces in source: the public browser client, Windows WPF, Avalonia desktop, and a .NET console client. The README describes Windows, Linux, and macOS compatibility for the Web architecture; tracked Avalonia profiles target Windows and Linux. Those targets do not mean all four clients have public downloads or were tested on every platform. There are three storage families in the source: SQL Server, which Web selects; an incomplete MySQL implementation; and filesystem storage used for configuration and desktop replays. [22], [24], [33], [34], [35], [36], [37], [38], [39], [40], [43]

## Future Directions: No First Commit Assigned

Future announcements may cover a 3D world renderer, voice, expanded sound effects and music, and AI integration. Dates, scope, and client support are to be determined. This is not a first introduction of all audio: the Web client already has a sound-effect path, and the Windows WPF client has a sound and music mixer. In the checked browser play code, the music callback does not start playback. [41], [42], [45]

## Related Articles

- [The Vision for AngbandOS](https://angbandos.skarstech.com/wiki-qa/?page_id=1645&preview=true)
- [Origins of Angband](https://angbandos.skarstech.com/wiki-qa/?page_id=1646&preview=true)
- [Credits](https://angbandos.skarstech.com/wiki-qa/?page_id=1647&preview=true)

## References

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
[46]: https://github.com/marcjohnston/AngbandOS/commit/d978ed47115a0e7bcb3e75cfcc4ebca3fb2f9754
[47]: https://github.com/marcjohnston/AngbandOS/commit/89a7021d00360b6f7e133748e332b5d5ce5f6727
[48]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/Hubs/SpectatorHub/SpectatorHub.cs#L38-L58
[49]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/ClientApp/src/app/watch/watch.component.ts
[50]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Core/GameStateBag/RestoreGameState.cs#L370-L405
[51]: https://github.com/marcjohnston/AngbandOS/commit/893931ca3367abcd4dfe65b242749491d35dc4c7
[52]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Core/Game.cs#L419-L437
[53]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Core/Game.cs#L1581-L1627
[54]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/ClientApp/src/app/home/home.component.html#L105-L146
[55]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/Hubs/GameHostHub/ReplayGameRunContext.cs#L25-L58
[56]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/Services/GameService.cs#L255-L268
[57]: https://angband.readthedocs.io/en/stable/command.html
[58]: https://sites.google.com/site/broguegame/home
[59]: https://github.com/crawl/sequell/blob/master/docs/listgame.md
[60]: https://github.com/marcjohnston/AngbandOS/commit/3a60ffa2dc4e97aaf2d5cfd5788857d1602395e0
[61]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/wiki/research/reports/implementation-verification-39.md
[62]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/Hubs/GameHostHub/PlayNewGameRunContext.cs#L34-L49
[63]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/Hubs/GameHostHub/PlayExistingGameRunContext.cs#L40-L55
[64]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.SqlPersistentStorage/SqlWebPersistentStorage.cs#L213-L257
[65]: https://github.com/marcjohnston/AngbandOS/commit/de56d81d09c846ce33f68924739511249f284610
[66]: https://github.com/marcjohnston/AngbandOS/commit/3d3816c2e6d1407745fe8e6c0b210a65f6d21a42
[67]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Avalonia/MainWindow.axaml.cs#L48-L96
[68]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Core.Interface.Configuration/RaceGameConfiguration.cs#L6-L61
[69]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/Controllers/GamesController.cs#L177-L185
[70]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/ClientApp/src/app/game-designer/game-designer.component.ts#L374-L403
[71]: https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Core.Interface.Metadata.Scaffolding/Program.cs#L419-L503
[72]: https://github.com/marcjohnston/AngbandOS/commit/50e8dd9633ceb148e43776955492d62638cb2365
[73]: https://github.com/marcjohnston/AngbandOS/commit/362d03c917b7d3afa941b87536a30f669c50a435
[74]: https://github.com/marcjohnston/AngbandOS/commit/726d2a229350b0921da73624ddfe0bb767777fcc
[75]: https://github.com/marcjohnston/AngbandOS/commit/65881efeb513cd43da50010bd7ecfc219d8eed32
[76]: https://github.com/marcjohnston/AngbandOS/commit/48b66fe3c961ec7b4bd206bbbb2d20110552e25b
[77]: https://github.com/marcjohnston/AngbandOS/commit/bb40064c74e72f654a2a93c07cb9eb5cfb2fde3c
[78]: https://github.com/marcjohnston/AngbandOS/commit/d1e213ca9d48e030f60745dbae6e29214b9c0cf1
[79]: https://github.com/marcjohnston/AngbandOS/commit/b3f15168cf7ea7ef036321bb8381ab4f95798a55
[80]: https://github.com/marcjohnston/AngbandOS/commit/7a345c9f3d3c8975d00616b2bb049128a8a881c5
[81]: https://github.com/marcjohnston/AngbandOS/commit/3a26184bbc5dc785af6db02e094b064dd61d7a9b
[82]: https://github.com/marcjohnston/AngbandOS/commit/9089d99d9cccde847842b5b84cdad886ca58819a
[83]: https://github.com/marcjohnston/AngbandOS/commit/c2477f953d103261c5f99dfbc8b7ccb6ca8e0251
[84]: https://github.com/marcjohnston/AngbandOS/commit/fb452bb08cfb8ed185ae1dc42241dab7849e815c
[85]: https://github.com/marcjohnston/AngbandOS/blob/d978ed47115a0e7bcb3e75cfcc4ebca3fb2f9754/AngbandOS.Web/ClientApp/src/app/chat/chat.component.ts
[86]: https://github.com/marcjohnston/AngbandOS/blob/d978ed47115a0e7bcb3e75cfcc4ebca3fb2f9754/AngbandOS.Web/ClientApp/src/app/watch/watch.component.ts
[87]: https://github.com/marcjohnston/AngbandOS/commit/fc8b7de51c421b88b8883838a2ce0fdf99634ae4
[88]: https://github.com/marcjohnston/AngbandOS/commit/259722c332982a8cb97a9fe8a78b686028e7133a
[89]: https://github.com/marcjohnston/AngbandOS/commit/8f355b73d3722217e13c649eb0b99ac856f3c13a
[90]: https://github.com/marcjohnston/AngbandOS/commit/d5a7b941cea5e3a80bb990cb34be15f0a76edf75
[91]: https://github.com/marcjohnston/AngbandOS/commit/fcafb90207856f74f2ed778cb47ae261468d948a
[92]: https://github.com/marcjohnston/AngbandOS/commit/6f214fdd7c6a4da0292a5521be41480959065f4d
[93]: https://github.com/marcjohnston/AngbandOS/commit/42313d33956af69f0a180e9f07213df6e246d220
[94]: https://github.com/marcjohnston/AngbandOS/commit/90118e81fb8243a28f906c8aa67d7700bfc75fc0
[95]: https://github.com/marcjohnston/AngbandOS/commit/39115d40432e0ec24b5732fa9cd551de94f78634
[96]: https://github.com/marcjohnston/AngbandOS/commit/00e392b0ae45d3e338ffa093c9b2947e9e6eaf0b
[97]: https://github.com/marcjohnston/AngbandOS/commit/24eab52f53998a2d5af60804981347f0d47b5ee7

Last updated: December 2026
