# SWangband

**Status:** QA editorial draft · **Last checked:** 2026-12-19  
**Preview:** [SWangband](https://angbandos.skarstech.com/wiki-qa/?page_id=6110&preview=true)  
**Verified source revision:** `3ce94ad91ec626166c20a3d20f921d54e3c1c888`

| Field | Verified value | Evidence |
| --- | --- | --- |
| Author / last documented maintainer | swares | [Original project](https://github.com/swares/SWangband) |
| Current version | 1.0.0 (Windows package) | [Official release](https://github.com/swares/SWangband/releases/tag/v1.0.0) |
| First public release | June 20, 2026 (earliest verified package) | [Release/date evidence](https://github.com/swares/SWangband/releases/tag/v1.0.0) |
| Last maintained | June 20, 2026 (verified release and source) | [Source and release](https://github.com/swares/SWangband) |
| Website | No separate site verified; official repository listed below. | Not applicable |
| Source repository | [https://github.com/swares/SWangband](https://github.com/swares/SWangband) | GitHub project |

Second Wind Angband is a 4.2.6 fork with optional survival charges, depth-sensitive shops and a visible threat meter.

## Origins and Release History

The developer describes this as a single-player Angband 4.2.6 modification. The earliest retained release is the 1.0.0 Windows package from June 20, 2026; the repository already existed before that package.

The pinned damage handler is more specific than the README: a successful Second Wind normally moves the player one dungeon level up. In town, or in a forced-descent game, it attempts a teleport instead. It does not simply resume on the same square.

## Notable Differences

- A second chance after a fatal hit - With the birth option enabled and a charge available, a fatal hit spends one charge, restores half maximum health and clears several harmful statuses. The Bookseller can restore a spent charge for gold and experience, with a deeper-exploration requirement between recharges.
- Three initial presets - Wanderer starts with three charges and no selling, Adventurer with one charge and the standard economy, and Legend with no charge or threat meter. The preset is a starting point rather than a claim that the Legend ruleset removes the fork’s other changes.
- A changing town and threat readout - Living Stores cycles merchandise and uses dungeon progress when stocking, while the optional sidebar threat meter gauges visible monsters and current health.

## Sources

- [Original Windows release](https://github.com/swares/SWangband/releases/tag/v1.0.0)
- [Developer’s overview and presets](https://github.com/swares/SWangband/blob/3ce94ad91ec626166c20a3d20f921d54e3c1c888/README.md)
- [Death interception and relocation](https://github.com/swares/SWangband/blob/3ce94ad91ec626166c20a3d20f921d54e3c1c888/src/player-util.c#L199-L252)
- [Recharge costs and depth gate](https://github.com/swares/SWangband/blob/3ce94ad91ec626166c20a3d20f921d54e3c1c888/src/ui-store.c#L425-L480)
- [Living Stores implementation](https://github.com/swares/SWangband/blob/3ce94ad91ec626166c20a3d20f921d54e3c1c888/src/store.c#L58-L195)
