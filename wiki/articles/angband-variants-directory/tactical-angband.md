# Tactical Angband

Last substantive update: December 18, 2026. [Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=4974&preview=true).

| Field | Value |
|---|---|
| Short Description | A direct Angband fork with a shorter dungeon, fewer emergency escapes, and more weight on each melee strike. |
| Author | Tom Morton |
| Current Maintainer | Tom Morton (last verified release maintainer) |
| Current Version | 0.8.1 stable; 0.9beta2 prerelease |
| First Release Date | November 25, 2022 (0.3-4.2.4 prerelease) |
| Last Maintained Date | January 22, 2026 (latest verified release) |
| Website URL | [Tactical Angband project](https://github.com/tomm/tactical-angband) |
| GitHub Repository | [https://github.com/tomm/tactical-angband](https://github.com/tomm/tactical-angband) |

## Origins and Release History

Tom Morton published Tactical Angband’s earliest verified downloadable build on November 25, 2022. GitHub marks 0.3-4.2.4 as a prerelease, and its release notes describe it as the initial release. The following day’s forum announcement explained the project’s goal: keep Angband familiar while shortening long runs and making positioning and escape choices matter more.

The latest verified stable release is 0.8.1 (January 21, 2024), with packages for Windows, macOS, Nintendo DS and Nintendo 3DS, plus a source archive. The newer 0.9beta2 (January 22, 2026) is a prerelease that merged vanilla Angband 4.2.6; its listed binaries cover Windows and macOS. The pinned README still describes its change list relative to 4.2.5. Treat the README as a design summary, not an exact version label or an exhaustive 4.2.6 diff.

## Notable Differences

- A shorter dungeon - There are 50 floors instead of 100, but depth advances by two at a time so native monster and item depth bands still matter. Maps are smaller, and both the player and monsters see up to ten squares.
- One attack, more weight behind it - Melee uses Might to scale a single strike instead of repeating several blows per turn. Most long-range teleport options are gone; tools that move or swap creatures and spells that lock doors give players more limited escapes.
- Less punishing monster magic - The variant lowers most breath and spell damage and makes summoning less potent. Sauron and Morgoth are exceptions to the general monster spell damage reduction.

## Sources

- [First public build, 0.3-4.2.4](https://github.com/tomm/tactical-angband/releases/tag/0.3-4.2.4)
- [Tom Morton’s forum announcement](https://angband.live/forums/forum/angband/variants/10543-announce-new-variant-tactical-angband)
- [Developer’s gameplay notes](https://github.com/tomm/tactical-angband/blob/06a3ea6aad49f4101f9dc219dbfba0529504b176/README.md)
- [Stable 0.8.1 and its distribution files](https://github.com/tomm/tactical-angband/releases/tag/0.8.1)
- [0.9beta2 prerelease](https://github.com/tomm/tactical-angband/releases/tag/0.9beta2)
- [Commit merging vanilla Angband 4.2.6](https://github.com/tomm/tactical-angband/commit/06a3ea6aad49f4101f9dc219dbfba0529504b176)
