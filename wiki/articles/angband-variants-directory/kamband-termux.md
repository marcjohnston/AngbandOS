# Kamband Termux

A Kamband 2.1 continuation that runs in Android’s Termux terminal and later adds its own dungeon-generation rules.

Kamband Termux started as RatScratcher’s Android terminal port of Ivan Tkatchev’s Kamband 2.1. The November 2025 project README documents the port, but neither that commit nor the repository creation date gives a first packaged release date.

The later source is more than a compatibility port. Its generator divides floors into different sectors and dispatches distinct builders for places such as dark areas, shifting mazes and caverns. The first documented port snapshot lacks that sector generator. The reviewed July 2026 source identifies itself as 2.1.12, separate from the original Kamband release numbering.

## Notable differences

- Sector-based dungeon layout - Floor regions can use different builders, such as a shifting maze or a cavern. This is a change to the dungeon generator, not just a terminal display setting.
- Android terminal support - The project documents playing with a curses interface in Termux instead of requiring a separate graphical Android client.

## Verification

- Source commit: `ad9196385d543ae50d9fa261475943ffcfd11f01`.
- Confirmed WordPress Wiki QA draft #6520, canonical variant index and sidebar, and reciprocal link from Kamband #2067.
- Dates denote documented source activity; first packaged release remains unverified. Source inspection did not execute the port.

## Sources

- [Maintainer’s documented November 2025 port](https://github.com/RatScratcher/Kamband-termux/blob/660f757f531e923e2f7072573b757cbdf3a76d2c/README)
- [Early generator before sector-based layouts](https://github.com/RatScratcher/Kamband-termux/blob/660f757f531e923e2f7072573b757cbdf3a76d2c/src/generate.c)
- [Sector assignment and special layout builders](https://github.com/RatScratcher/Kamband-termux/blob/ad9196385d543ae50d9fa261475943ffcfd11f01/src/generate.c#L6589-L6693)
- [Source version 2.1.12](https://github.com/RatScratcher/Kamband-termux/blob/ad9196385d543ae50d9fa261475943ffcfd11f01/src/defines.h#L42-L50)
- [Latest default-branch commit verified](https://github.com/RatScratcher/Kamband-termux/commit/ad9196385d543ae50d9fa261475943ffcfd11f01)
- [GitHub releases](https://github.com/RatScratcher/Kamband-termux/releases)
