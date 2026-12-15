# Phase 1I: Native Angband amulets and rings, per entry

Pinned native Angband 4.2.6 (`f3082213b73f3e463e3d0d60bff4b00462beae6e`). The [structured evidence](native-jewelry-verification.json) lists each ordinary and fixed entry, source location, configured effects, and engine-generated display-name evidence. No AngbandOS pack data was consulted.

| Family | Ordinary kinds | Fixed artifacts | Runtime match |
|---|---:|---:|---|
| Amulets | 17 | 5 | 22/22 |
| Rings | 30 | 6 | 36/36 |

## What the native engine confirmed

Built the unmodified release with the upstream spoiler front end, then ran its standard object and fixed artifact reports with isolated writable storage. Each of the 58 source records matched exactly one name in its respective runtime report, and no emitted jewelry record was left unmatched. This tests registration and the engine’s spoiler rendering, not a playthrough, ordinary UI rendering, observed drops, or attempted activations.

Ordinary jewelry may show a generated flavor prefix. It is not part of a stable name such as **Amulet of Devotion** or **Ring of Searching**. Fixed names are composed from separate base and artifact strings. The runtime headings confirmed **Amulet of Carlammas**, **Pendant of Ingwë**, **Necklace of the Dwarves**, **Elfstone 'Elessar'** and **Jewel 'Evenstar'**, as well as the six fixed rings. Evidence: [src/obj-desc.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-desc.c#L89-L126), [src/obj-desc.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-desc.c#L325-L339) and [src/wiz-spoil.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/wiz-spoil.c#L434-L455).

## How to read availability

- All 47 ordinary entries have nonzero native allocation weight. Their configured intervals refer to the selection level; occasional level boosts can let an object appear earlier than its interval might imply. These fields are not guaranteed actual dungeon depths, and weights are not absolute percentages. [src/obj-make.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-make.c#L93-L113), [src/obj-make.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-make.c#L1114-L1134).
- The 11 fixed entries resolve to special artifact bases created during parse. In the normal fixed set, the special generation path checks whether artifacts are enabled, whether the player is in town, prior creation, soft minimum and strict maximum player depths, and a rarity roll. Shops' random generation disallows artifacts. Do not promise fixed-set availability in random-artifact mode or mark a commented-out record as active. [src/obj-init.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-init.c#L146-L168), [src/obj-init.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-init.c#L2706-L2728), [src/obj-make.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-make.c#L578-L638), [src/store.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/store.c#L1189-L1203).
- The Magic Shop explicitly includes Resist Acid and Slow Digestion amulets and four named ring kinds in its normal stock rules. That is not a guarantee of inventory at any visit. Black Market random stock follows a different path and filters cursed, damaged, or low-value candidates as applicable; no individual availability claim is based on the spoiler report. [lib/gamedata/store.txt](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/store.txt#L183-L208), [src/store.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/store.c#L1152-L1228).
- No ego directive targets amulets or rings in the pinned data. That does not prevent general curses or other generation effects. The Teleportation jewelry definitions wire a teleportation curse, not an on-demand escape. The Speed ring can receive extra speed beyond the base expression; do not present the base roll as a hard ceiling. [lib/gamedata/curse.txt](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/curse.txt#L104-L113), [src/obj-make.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-make.c#L974-L993).

## Effect cautions retained with the records

Separate equipped bonuses, item-damage protection, curses and deliberate activation. For example, Elessar's wired activation heals and explicitly clears cuts, even though the short runtime description only mentions healing. The One Ring's activation can select harmful and beneficial branches; “activates” is not the same as a guaranteed beneficial effect. Use the structured flags and operation records with their source links, not a calculation transplanted into AngbandOS. [lib/gamedata/activation.txt](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/activation.txt#L171-L179), [src/effect-handler-general.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/effect-handler-general.c#L3512-L3590).

## Reproduce the output

Use the upstream 4.2.6 source and its `Makefile.std`, enable `USE_SPOIL` and include `main-spoil.o`. Run the native spoiler mode (`-mspoil -- -o object-report.txt -a artifact-report.txt`) with explicit disposable user/save/score/panic/archive folders. Do not use a player’s existing save or enable a random-artifact seed for this standard dataset. Only the reconciled research records are committed, not the original game outputs.

Next: apply per-entry verification to item families with class, use-effect and availability differences. No actual article, TOC, game code, or WordPress changes.
