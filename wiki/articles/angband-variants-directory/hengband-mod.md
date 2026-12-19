# Hengband Mod

Tanguband’s modified Hengband branch lowers base experience thresholds and changes quest maps and supplies.

- Author: Tanguband (mod branch); Hengband developers (base game)
- Maintainer: No active maintainer for this mod branch verified
- Verified version: 3.0.0 Alpha 44-based source snapshot (December 4, 2022)
- First release: Unknown; source snapshot verified for December 2022
- WordPress QA draft: https://angbandos.skarstech.com/wiki-qa/?page_id=6575&preview=true

## Origins and Release History

Hengband Mod is the source fork whose Japanese version string adds 改, meaning modified. It is distinct from the main Hengband project and from Tanguband’s separate Tangband game. The modifications are in the game’s data and code, not just a translation or a build for another platform.

The December 2022 snapshot incorporates upstream Hengband 3.0.0 Alpha 44 and still changes the experience tables, quest files and artifact generator. That date identifies the inspected source commit, not a confirmed first public binary release.

## Notable Differences

- Lower base experience requirements: The mod’s normal level table requires 440 base experience at level 20, compared with 4,400 in the same upstream Alpha 44 snapshot. Race and class adjustments are applied separately.
- Edited quest layouts and supplies: The first thieves’ quest adds rows of Restore Mana potions. The Dump Witness quest adds deep water, a novice mage and supplies including a brass lantern and oil.

## Sources

- [Maintainer’s fork and project name](https://github.com/tanguband/hengband_mod)
- [Verified December 2022 mod commit](https://github.com/tanguband/hengband_mod/commit/54fe194944d117aae9a7fb4d5c387445c2e7d148)
- [Mod version string](https://github.com/tanguband/hengband_mod/blob/54fe194944d117aae9a7fb4d5c387445c2e7d148/src/system/angband-version.cpp#L4-L12)
- [Modded experience tables](https://github.com/tanguband/hengband_mod/blob/54fe194944d117aae9a7fb4d5c387445c2e7d148/src/player/player-status-table.cpp#L25-L44)
- [Upstream Alpha 44 experience tables](https://github.com/tanguband/hengband_mod/blob/d982f95011e780daef1b04f84a06aea44d90f4c9/src/player/player-status-table.cpp#L25-L44)
- [First thieves’ quest](https://github.com/tanguband/hengband_mod/blob/54fe194944d117aae9a7fb4d5c387445c2e7d148/lib/edit/q0thief1.txt#L62-L84)
- [Dump Witness quest](https://github.com/tanguband/hengband_mod/blob/54fe194944d117aae9a7fb4d5c387445c2e7d148/lib/edit/q0dumpwitness.txt#L48-L92)

Compared fork 54fe194944d117aae9a7fb4d5c387445c2e7d148 to its upstream Alpha 44 merge d982f95011e780daef1b04f84a06aea44d90f4c9; 15 blob paths differ on the fork, including the quest layouts, experience tables, and artifact generator. No binary release or runtime execution claimed.
