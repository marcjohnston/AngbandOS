# Rocketband

A small experimental Angband fork with a distinct title screen and new in-game projectile and terrain interactions.

- **Author:** Chris Weisiger (fork); Angband contributors (base game)
- **Maintainer:** No active maintainer verified
- **Version:** 10000.0 in the April 2016 source, an in-game version string rather than a packaged release
- **First Release:** Unknown; fork-specific commits are dated March–April 2016
- **Last Maintained:** April 2016 (latest verified activity on the rockets branch)
- **Lineage:** Angband 4.0.4-era development source

## Origins and Release History

Rocketband is the rockets branch of Chris Weisiger’s Angband repository. The preserved source identifies itself as Rocketband and replaces the upstream 4.0.4 version string with 10000.0. This is the fork’s source label, not evidence of a numbered binary release.

The changes go beyond the title screen. The source adds an in-game projectile family and makes that effect interact with monsters, items and certain dungeon walls. It remains a turn-based Angband experiment, not a separate simulation or a game built from scratch.

## Notable Differences

- Updated randomized dungeon encounters: The branch adds the new in-game effect to both item data and monster spell data.
- Destructible dungeon walls: An April 2016 follow-up changes how the new effect interacts with walls on the dungeon map.

## Sources

- [Original source branch](https://github.com/ChrisWeisiger/angband/tree/0c5dac7d77dd5cbd2a4400d6dc91884e1e51fc17)
- [Preserved version declaration](https://github.com/ChrisWeisiger/angband/blob/0c5dac7d77dd5cbd2a4400d6dc91884e1e51fc17/src/buildid.h#L19-L35)
- [March 2016 game-data addition](https://github.com/ChrisWeisiger/angband/commit/e19d5a1df549e81db45ab67581b394287bceb3a5)
- [April 2016 dungeon-map interaction change](https://github.com/ChrisWeisiger/angband/commit/5fe81ddcb98e2fe71c88740b06a00d5655091b73)

QA draft #6688; verified December 19, 2026.
