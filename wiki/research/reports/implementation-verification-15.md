# Phase 1I: Native consumables, per entry

The [per-entry evidence](native-consumables-verification.json) reconciles 106 native Angband 4.2.6 records at `f3082213b73f3e463e3d0d60bff4b00462beae6e`: 41 potions, 39 scrolls, 14 foods and 12 mushrooms. All match a unique native report entry. Two scroll names are clipped by the fixed-width spoiler renderer; source names are retained and the clipped matches are flagged, not quoted as complete gameplay labels.

## Why presence is not the same as findability

- The two curse scrolls are registered with active effect directives but their allocation declarations are commented out. No normal random allocation is established. **Curse Armour** is the exact source kind name; **Curse Armor** is the American-English adaptation. Do not claim the exact phrase was observed in a live game. [lib/gamedata/object.txt](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L2972-L2992).
- Hard Biscuit, Flask of Whisky and Pint of Fine Wine likewise lack ordinary dungeon allocation directives, but the General Store includes them in normal stock choices. Do not label them unobtainable. [lib/gamedata/store.txt](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/store.txt#L21-L48).
- Mushroom of Turbulence is registered and appears in the native spoiler report, but both its allocation and effect lines are commented out. No ordinary drop or active consumption effect is established. This is precisely why unavailable and diagnostic records stay visible in research. [lib/gamedata/object.txt](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L585-L595).

## Action-family boundaries

Potion drinking and eating use the single-item path; scroll reading also checks reading eligibility. Effects that do not execute can have a restoration path, so a canceled targeted use is not automatically a spent consumable. Preserve the configured effect order and separately verify such branches before giving exact advice. [src/cmd-obj.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/cmd-obj.c#L739-L759), [src/cmd-obj.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/cmd-obj.c#L900-L932), [src/cmd-obj.c](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/cmd-obj.c#L578-L617).

This is corpus evidence. The game, TOC, article and publishing state were not changed.
