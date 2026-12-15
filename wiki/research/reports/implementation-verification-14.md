# Phase 1I: Native devices, per entry

Pinned native Angband 4.2.6. All 79 records in the [per-entry evidence](native-devices-verification.json) matched distinct engine-rendered names. The table gives registered kinds, not drop odds or a claim that every effect was exercised. Use the attached source locators for the native operations and their ordered effects.

| Family | Kinds matched | Operational distinction |
|---|---:|---|
| Wands | 30/30 | Require a remaining charge. The type requests aim even when the item's flavor is not yet known. |
| Staffs | 24/24 | Require a remaining charge. Do not assume all have an area effect or that none can require targeting; aim depends on the native effect. |
| Rods | 25/25 | Use a timeout rather than spending charges. An available rod in a stack is sufficient; an unknown rod can request aim even if its identified effect would not. |

The shared native use code checks device success and handles effects and accounting separately. Where available, initialized charge expressions or recharge expressions are included per entry. In a future article, explain the use paths without adding an AngbandOS shared formula article. [src/obj-tval.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-tval.c#L115-L123), [src/obj-util.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-util.c#L695-L714), [src/obj-util.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-util.c#L884-L916), [src/cmd-obj.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/cmd-obj.c#L424-L452).

Normal Magic Shop stock directives include six named wands and five staffs; no rod is explicitly nominated in those directives. This does not prove rods are unpurchasable, because Black Market/random stock and selling have other paths. Do not mistake configured selection bounds or values printed by the spoiler tool for exact drop chances or live prices. [lib/gamedata/store.txt](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/store.txt#L183-L208), [src/store.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/store.c#L1152-L1228).

No game code, catalog text, TOC, or publishing changes. The build and observation method is recorded in [report 13](implementation-verification-13.md).
