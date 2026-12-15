# Phase 1I: Native light sources and fuel, per entry

Pinned native Angband 4.2.6. The [structured verification](native-light-and-fuel-verification.json) reconciles all six records in scope against the compiled native object's report or fixed artifact report: two ordinary lights, three fixed lights, and one oil flask. This is observed registration and spoiler rendering, with use behavior inspected in source, not a gameplay trial.

| Record | Verified distinction |
|---|---|
| Wooden Torch | Fuel depletes; the exhausted torch is removed by the burn-out path. |
| Lantern | Refillable, and can receive a flask or the remaining fuel in another lantern. |
| Flask of oil | Consumable fuel for a refillable lantern, or an exploding thrown item. |
| Phial of Galadriel | Fuel-free light; local illumination when activated. |
| Star of Elendil | Fuel-free light; nearby mapping when activated. |
| Arkenstone of Thráin | Fuel-free light; level-wide illumination and mapping when activated. |

Town daylight and no-fuel flags bypass ordinary burning. The General Store lists torches and oil under always-stock directives. A store rule does not establish that other light sources are never seen in a store. Evidence: [src/player-util.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/player-util.c#L682-L731), [src/obj-util.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-util.c#L741-L758), [src/cmd-obj.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/cmd-obj.c#L1008-L1059), [lib/gamedata/store.txt](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/store.txt#L21-L48). Fixed effects retain separate activation references. The commented Palantir light definition is not an active fixed light entry.

No authored articles, code, TOC or WordPress changes.
