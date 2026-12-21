# AVABand

An independent C# and Avalonia reimplementation of Angband 4.2 with new quest, companion, and challenge systems for desktop play.

| Field | Verified value |
| --- | --- |
| Author | Lonnie Watson (Harlock123) |
| Current maintainer | Harlock123 (maintainer of the official repository) |
| Current version | 1.1.1 (latest verified stable release) |
| First public evidence | By September 30, 2026 (author’s public download announcement); stable 1.0.0 on November 18, 2026 |
| Last maintained | December 17, 2026 (latest verified stable release) |
| Lineage | Angband 4.2 series, principally 4.2.5 as the documented gameplay reference |
| Classification | Independent C# implementation with variant gameplay, not an AngbandOS client or a presentation-only port |
| Repository | [Original project](https://github.com/Harlock123/AVABand) |
| Source revision | `500a8199dc4c80a268247b5841c2f4b521df4a74` |

## Origins and Release History

Harlock123 introduced AVABand publicly by September 30, 2026, describing a C# engine port and downloadable Windows, macOS and Linux builds. The versioned project documentation identifies Angband 4.2.5 as the reference for many mechanics. The port keeps the Angband dungeon and core rules recognizable, but implements original features on top of them.

The first retained numbered stable release is 1.0.0, published November 18, 2026. GitHub lists 1.1.1 on December 17, 2026. A separate rolling prerelease follows development, so its date does not establish the original public debut.

## Notable Differences

- Town quests and companions - The Prancing Pony offers quests and, when enabled for the run, recruits hirelings with their own turns. These allies are not available in the daily and weekly challenge modes.
- Seeded challenges - The daily dungeon and weekly challenges use seeded runs and keep their outcomes apart from the ordinary game’s records. The weekly challenge can also alter a rule for that run.
- Replay and graveyard - The game records play for replays; the graveyard can return to the final part of a fallen character’s run. The documentation also describes saving challenge replays as files to share.

## Sources

- [Author’s first public download announcement](https://www.reddit.com/r/roguelikes/comments/1wu7e93/i_have_created_a_new_angbandrogue_like_variant/)
- [Author’s public GitHub profile](https://github.com/Harlock123)
- [Versioned project documentation and feature descriptions](https://github.com/Harlock123/AVABand/blob/500a8199dc4c80a268247b5841c2f4b521df4a74/README.md)
- [First retained stable release](https://github.com/Harlock123/AVABand/releases/tag/v1.0.0)
- [Latest verified stable release and platform downloads](https://github.com/Harlock123/AVABand/releases/tag/v1.1.1)

QA review: [WordPress draft](https://angbandos.skarstech.com/wiki-qa/?page_id=5876&preview=true). Last checked 2026-12-18. First-party documentation, tags, metadata and commit evidence; these game builds were not run.
