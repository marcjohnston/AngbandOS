# Latest News: AngbandOS development retrospectives

Source: [AngbandOS Chronology](../history-of-angband/angbandos-chronology.md). Published on WordPress QA on December 17, 2026 only. News archive ordering uses the verified development milestone date (first tracked commit for each dated chronology topic; all first-commit dates UTC), not an original public announcement. Multiple capabilities introduced in one commit are covered together. Future work and the repository census are excluded. The 2018 contribution is context for the February 2022 import, not an AngbandOS announcement.

[QA Latest News archive](https://angbandos.skarstech.com/wiki-qa/latest-news/)

## 2026-12-11: The Wiki Rebuild Gets Its First Architecture Commit

[QA WordPress post 2747](https://angbandos.skarstech.com/wiki-qa/retrospective-2026-12-11-the-wiki-rebuild-gets-its-first-architecture-commit/) · `retrospective-2026-12-11-the-wiki-rebuild-gets-its-first-architecture-commit`

Retrospective on the December 11, 2026 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The new Wiki began with a publishing architecture that separated first-time guidance, game documentation, and the work of designing or developing AngbandOS. The project then mapped legacy sources to the new structure and checked gameplay claims against the relevant implementation. Content and illustration masters are kept with that research in GitHub.

- [Milestone commit: Add AngbandOS Wiki content and publishing architecture](https://github.com/marcjohnston/AngbandOS/commit/c2477f953d103261c5f99dfbc8b7ccb6ca8e0251)
- [Supporting source 28](https://github.com/marcjohnston/AngbandOS/commit/1b50571b84f911dd12b01b578bdbde538dc72665)
- [Supporting source 29](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/wiki/research/reports/implementation-verification-closeout.md)
- [Supporting source 30](https://github.com/marcjohnston/AngbandOS/commit/5df39cef859b7a77c616213b5b79356eb0d17cf9)

## 2026-10-16: C# Annotations Start Driving the Game Designer

[QA WordPress post 2748](https://angbandos.skarstech.com/wiki-qa/retrospective-2026-10-16-c-annotations-start-driving-the-game-designer/) · `retrospective-2026-10-16-c-annotations-start-driving-the-game-designer`

Retrospective on the October 16, 2026 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The project began describing editor fields on the C# configuration properties themselves. The generator could read those annotations and produce metadata for the browser’s editor tree and controls. This brought the browser field definitions closer to the code without implying a finished public editor.

- [Milestone commit: Bind phase no longer sends RestoreGameState.  RestoreGame now phase 3.  Added InitializationComplete phase.](https://github.com/marcjohnston/AngbandOS/commit/3a26184bbc5dc785af6db02e094b064dd61d7a9b)
- [Supporting source 82](https://github.com/marcjohnston/AngbandOS/commit/9089d99d9cccde847842b5b84cdad886ca58819a)
- [Supporting source 69](https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/Controllers/GamesController.cs#L177-L185)
- [Supporting source 70](https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/ClientApp/src/app/game-designer/game-designer.component.ts#L374-L403)
- [Supporting source 71](https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Core.Interface.Metadata.Scaffolding/Program.cs#L419-L503)

## 2026-06-19: Web Replay Moves Toward Game Recovery

[QA WordPress post 2750](https://angbandos.skarstech.com/wiki-qa/retrospective-2026-06-19-web-replay-moves-toward-game-recovery/) · `retrospective-2026-06-19-web-replay-moves-toward-game-recovery`

Retrospective on the June 19, 2026 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The first dedicated Web recovery run context appeared in June 2026. A later commit showed replay viewing and recovery working together. Viewing plays the retained recording; recovery uses it to create a fresh save rather than overwriting the old one. It is not a public archive of everyone’s games.

- [Milestone commit: Complete update of the web product, game load and play sequencing in the game server, replay etc.](https://github.com/marcjohnston/AngbandOS/commit/259722c332982a8cb97a9fe8a78b686028e7133a)
- [Supporting source 80](https://github.com/marcjohnston/AngbandOS/commit/7a345c9f3d3c8975d00616b2bb049128a8a881c5)
- [Supporting source 55](https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/Hubs/GameHostHub/ReplayGameRunContext.cs#L25-L58)
- [Supporting source 56](https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Web/Services/GameService.cs#L255-L268)

## 2026-06-14: An Avalonia Desktop Client Takes Shape

[QA WordPress post 2749](https://angbandos.skarstech.com/wiki-qa/retrospective-2026-06-14-an-avalonia-desktop-client-takes-shape/) · `retrospective-2026-06-14-an-avalonia-desktop-client-takes-shape`

Retrospective on the June 14, 2026 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The first Avalonia project added another desktop interface alongside the original Windows WPF client. Avalonia handles the window and input while the shared engine runs the game. The tracked build profiles name Windows and Linux; they do not establish a tested macOS release.

- [Milestone commit: Avalonia project added.  Working but slow.  Lots of updates are needed.](https://github.com/marcjohnston/AngbandOS/commit/de56d81d09c846ce33f68924739511249f284610)
- [Supporting source 23](https://github.com/marcjohnston/AngbandOS/commit/54bea488c0eeb7cb58673735810c5fd8e74b0ff1)
- [Supporting source 66](https://github.com/marcjohnston/AngbandOS/commit/3d3816c2e6d1407745fe8e6c0b210a65f6d21a42)
- [Supporting source 67](https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Avalonia/MainWindow.axaml.cs#L48-L96)

## 2026-03-25: A New Save and Restore Format Begins

[QA WordPress post 2751](https://angbandos.skarstech.com/wiki-qa/retrospective-2026-03-25-a-new-save-and-restore-format-begins/) · `retrospective-2026-03-25-a-new-save-and-restore-format-begins`

Retrospective on the March 25, 2026 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

GameStateBag marked the start of a replacement for .NET BinaryFormatter. Instead of just saving a character sheet, AngbandOS needed to reconstruct the dungeon and keep references to the same restored objects. Later same-build tests verified that play could resume after saving; that did not establish compatibility with old saves.

- [Milestone commit: GameStateBag added.  Preparations for game save WIP.](https://github.com/marcjohnston/AngbandOS/commit/b3f15168cf7ea7ef036321bb8381ab4f95798a55)
- [Supporting source 50](https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Core/GameStateBag/RestoreGameState.cs#L370-L405)
- [Supporting source 61](https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/wiki/research/reports/implementation-verification-39.md)

## 2025-12-27: The Web Client Reaches Angular 21

[QA WordPress post 2752](https://angbandos.skarstech.com/wiki-qa/retrospective-2025-12-27-the-web-client-reaches-angular-21/) · `retrospective-2025-12-27-the-web-client-reaches-angular-21`

Retrospective on the December 27, 2025 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The Web client moved through several Angular versions in December 2025. The December 27 repository checkpoint records Angular 21 working. This was a browser framework change rather than a change to dungeon rules.

- [Milestone commit: v21 working.  removing ngzone](https://github.com/marcjohnston/AngbandOS/commit/24eab52f53998a2d5af60804981347f0d47b5ee7)

## 2025-02-28: Vault Layouts Move Into GamePacks

[QA WordPress post 2753](https://angbandos.skarstech.com/wiki-qa/retrospective-2025-02-28-vault-layouts-move-into-gamepacks/) · `retrospective-2025-02-28-vault-layouts-move-into-gamepacks`

Retrospective on the February 28, 2025 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The Cthangband GamePack gained vault layouts that had been built into the core. A vault is a predesigned dungeon room. Moving its definition into a pack made it possible to supply a different layout while the same engine handled placement and play.

- [Milestone commit: Vaults have been moved into the Cthangband game pack.  With the addition of a project reference and a GlobalUsing The original singletons are now being removed from the Core.](https://github.com/marcjohnston/AngbandOS/commit/00e392b0ae45d3e338ffa093c9b2947e9e6eaf0b)

## 2024-11-19: Replay Mode Begins Recording Runs

[QA WordPress post 2754](https://angbandos.skarstech.com/wiki-qa/retrospective-2024-11-19-replay-mode-begins-recording-runs/) · `retrospective-2024-11-19-replay-mode-begins-recording-runs`

Retrospective on the November 19, 2024 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The first replay commit started recording the information needed to repeat a run. Seed recording and persistence followed; a separate commit reported replay working that month. Unlike loading a save or watching a video, this approach can rebuild a run by starting the engine from its recorded seed and feeding it the original inputs.

- [Milestone commit: Ability to record game and replay has been started.  Missing Random.Seed.](https://github.com/marcjohnston/AngbandOS/commit/bb40064c74e72f654a2a93c07cb9eb5cfb2fde3c)
- [Supporting source 78](https://github.com/marcjohnston/AngbandOS/commit/d1e213ca9d48e030f60745dbae6e29214b9c0cf1)
- [Supporting source 52](https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Core/Game.cs#L419-L437)
- [Supporting source 53](https://github.com/marcjohnston/AngbandOS/blob/89f4afe1bf86d39cc0e36271c92d82267bbc57f9/AngbandOS.Core/Game.cs#L1581-L1627)

## 2024-10-12: A Game Designer Draft Connects to the Web Server

[QA WordPress post 2755](https://angbandos.skarstech.com/wiki-qa/retrospective-2024-10-12-a-game-designer-draft-connects-to-the-web-server/) · `retrospective-2024-10-12-a-game-designer-draft-connects-to-the-web-server`

Retrospective on the October 12, 2024 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The Web Game Designer moved beyond its placeholder and requested the server’s default game configuration. Developers could work with actual game definitions in the browser. This was a development milestone, not a public GamePack publishing feature.

- [Milestone commit: Web GameDesigner WIP.](https://github.com/marcjohnston/AngbandOS/commit/39115d40432e0ec24b5732fa9cd551de94f78634)
- [Supporting source 76](https://github.com/marcjohnston/AngbandOS/commit/48b66fe3c961ec7b4bd206bbbb2d20110552e25b)

## 2024-05-22: The First Roll Expression Reaches the Engine

[QA WordPress post 2758](https://angbandos.skarstech.com/wiki-qa/retrospective-2024-05-22-the-first-roll-expression-reaches-the-engine/) · `retrospective-2024-05-22-the-first-roll-expression-reaches-the-engine`

Retrospective on the May 22, 2024 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The first verified parser work used a roll expression to set starting gold. Item recharge times followed. Putting the expression in configuration let designers specify the roll while the engine remained responsible for evaluating it.

- [Milestone commit: InitialGoldPiecesRoll is now bound.](https://github.com/marcjohnston/AngbandOS/commit/42313d33956af69f0a180e9f07213df6e246d220)
- [Supporting source 94](https://github.com/marcjohnston/AngbandOS/commit/90118e81fb8243a28f906c8aa67d7700bfc75fc0)
- [Supporting source 9](https://github.com/marcjohnston/AngbandOS/commit/fc8b7de51c421b88b8883838a2ce0fdf99634ae4)

## 2024-03-05: Widgets Take Over Parts of the Game Display

[QA WordPress post 2757](https://angbandos.skarstech.com/wiki-qa/retrospective-2024-03-05-widgets-take-over-parts-of-the-game-display/) · `retrospective-2024-03-05-widgets-take-over-parts-of-the-game-display`

Retrospective on the March 5, 2024 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

Properties, widgets, and formatters began to replace hand-written status redraws. Gold was an early example: the engine held the value, and the widget decided how to show it. Health and mana followed in the same month.

- [Milestone commit: Properties, widgets and property formatters are now working.](https://github.com/marcjohnston/AngbandOS/commit/6f214fdd7c6a4da0292a5521be41480959065f4d)

## 2024-01-31: The First GamePack Project

[QA WordPress post 2756](https://angbandos.skarstech.com/wiki-qa/retrospective-2024-01-31-the-first-gamepack-project/) · `retrospective-2024-01-31-the-first-gamepack-project`

Retrospective on the January 31, 2024 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

AngbandOS drafted its first GamePack project for the Cthangband-derived configuration. A compiled GamePack can build rules and content for the shared engine. JSON is a way to send the resulting settings to the browser or store them; it is not the same thing as the compiled pack.

- [Milestone commit: Drafted the Cthangband GamePack project.  Converted the interface definition methods into all virtuals in preparation.](https://github.com/marcjohnston/AngbandOS/commit/65881efeb513cd43da50010bd7ecfc219d8eed32)
- [Supporting source 12](https://github.com/marcjohnston/AngbandOS/commit/0ef8e342710eee0c66c1c49e107230f4abdef790)
- [Supporting source 76](https://github.com/marcjohnston/AngbandOS/commit/48b66fe3c961ec7b4bd206bbbb2d20110552e25b)

## 2023-07-17: Game Messages Get Their Own Window

[QA WordPress post 2759](https://angbandos.skarstech.com/wiki-qa/retrospective-2023-07-17-game-messages-get-their-own-window/) · `retrospective-2023-07-17-game-messages-get-their-own-window`

Retrospective on the July 17, 2023 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

Browser work in July introduced a pop-out game message window, then filled it with game messages. Players could read what had happened without covering the dungeon display. This was the in-game event log, separate from browser chat.

- [Milestone commit: The PlayComponent is now received the guid for new games being created.](https://github.com/marcjohnston/AngbandOS/commit/d5a7b941cea5e3a80bb990cb34be15f0a76edf75)
- [Supporting source 91](https://github.com/marcjohnston/AngbandOS/commit/fcafb90207856f74f2ed778cb47ae261468d948a)

## 2023-02-26: Laying the Groundwork for the Game Designer

[QA WordPress post 2763](https://angbandos.skarstech.com/wiki-qa/retrospective-2023-02-26-laying-the-groundwork-for-the-game-designer/) · `retrospective-2023-02-26-laying-the-groundwork-for-the-game-designer`

Retrospective on the February 26, 2023 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The first Game Designer commit added a route and configuration groundwork. The browser page was still a placeholder. An editor was in progress by November 2023, with the ability to fetch the default game configuration arriving later.

- [Milestone commit: Prep for Game Designer.](https://github.com/marcjohnston/AngbandOS/commit/726d2a229350b0921da73624ddfe0bb767777fcc)
- [Supporting source 84](https://github.com/marcjohnston/AngbandOS/commit/fb452bb08cfb8ed185ae1dc42241dab7849e815c)
- [Supporting source 95](https://github.com/marcjohnston/AngbandOS/commit/39115d40432e0ec24b5732fa9cd551de94f78634)

## 2023-02-23: MySQL Joins the Storage Experiments

[QA WordPress post 2760](https://angbandos.skarstech.com/wiki-qa/retrospective-2023-02-23-mysql-joins-the-storage-experiments/) · `retrospective-2023-02-23-mysql-joins-the-storage-experiments`

Retrospective on the February 23, 2023 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The project added a MySQL driver next to the SQL Server route. The experiment tested whether the Web service could use a different storage system. The Web service later returned to SQL Server after problems saving large game states through MySQL.

- [Milestone commit: MySql support working.](https://github.com/marcjohnston/AngbandOS/commit/8f355b73d3722217e13c649eb0b99ac856f3c13a)
- [Supporting source 34](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.Web/Program.cs)
- [Supporting source 36](https://github.com/marcjohnston/AngbandOS/blob/fc4001c060f3e46e4cb3bfe2f6fbbb5d81e79341/AngbandOS.PersistentStorage.MySql/MySqlWebPersistentStorage.cs)

## 2022-10-27: A Shared Engine, Web Play, Watch Mode, and Chat

[QA WordPress post 2761](https://angbandos.skarstech.com/wiki-qa/retrospective-2022-10-27-a-shared-engine-web-play-watch-mode-and-chat/) · `retrospective-2022-10-27-a-shared-engine-web-play-watch-mode-and-chat`

Retrospective on the October 27, 2022 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

One server merge brought together the shared game engine, browser client, live spectators, and browser chat. The spectator view let someone follow an active game without taking control. Chat let players talk outside the game’s command stream. The merge records these capabilities in source, but it does not establish the first day players could access them publicly.

- [Milestone commit: Server (#4)](https://github.com/marcjohnston/AngbandOS/commit/d978ed47115a0e7bcb3e75cfcc4ebca3fb2f9754)
- [Supporting source 47](https://github.com/marcjohnston/AngbandOS/commit/89a7021d00360b6f7e133748e332b5d5ce5f6727)
- [Supporting source 85](https://github.com/marcjohnston/AngbandOS/blob/d978ed47115a0e7bcb3e75cfcc4ebca3fb2f9754/AngbandOS.Web/ClientApp/src/app/chat/chat.component.ts)
- [Supporting source 86](https://github.com/marcjohnston/AngbandOS/blob/d978ed47115a0e7bcb3e75cfcc4ebca3fb2f9754/AngbandOS.Web/ClientApp/src/app/watch/watch.component.ts)

## 2022-08-04: From CSV Files to Game Definitions

[QA WordPress post 2762](https://angbandos.skarstech.com/wiki-qa/retrospective-2022-08-04-from-csv-files-to-game-definitions/) · `retrospective-2022-08-04-from-csv-files-to-game-definitions`

Retrospective on the August 4, 2022 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The first verified scaffolding pass generated C# definitions for base item types from inherited CSV data. It provided a way to preserve the original game content while moving toward definitions the shared engine could use. An October commit records that the remaining CSV files, including fixed artifacts, had been scaffolded.

- [Milestone commit: Items scaffolded.  BaseItemTypes deleted.](https://github.com/marcjohnston/AngbandOS/commit/362d03c917b7d3afa941b87536a30f669c50a435)
- [Supporting source 3](https://github.com/marcjohnston/AngbandOS/commit/4194432caa2364025dfe5f9d5efd57f55dc7876c)

## 2022-02-17: The C# and WPF Code Arrives in the Repository

[QA WordPress post 2764](https://angbandos.skarstech.com/wiki-qa/retrospective-2022-02-17-the-c-and-wpf-code-arrives-in-the-repository/) · `retrospective-2022-02-17-the-c-and-wpf-code-arrives-in-the-repository`

Retrospective on the February 17, 2022 milestone. First published as a QA news article on December 17, 2026; the archive date is the development milestone, not an original announcement or release date.

The first repository commit imported the existing Cthangband C# code and its Windows Presentation Foundation (WPF) display. Dean Anderson had already announced his C-to-C# rewrite in 2018; February 2022 dates the import that AngbandOS built on, not the rewrite itself.

- [Milestone commit: First commit of existing code](https://github.com/marcjohnston/AngbandOS/commit/50e8dd9633ceb148e43776955492d62638cb2365)
- [Supporting source 1](https://angband.live/forums/forum/angband/variants/8762-announce-cthangband-6-0-20th-anniversary-edition-released)
- [Supporting source 2](https://github.com/marcjohnston/AngbandOS/tree/b019c12e4e88b9b08ce87d366ac8e82ee014243b)
