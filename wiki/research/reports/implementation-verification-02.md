# Phase 1I: Beginner lessons and native Catalog gaps

Static source and data inspection at native Angband 4.2.6 (`f3082213b73f3e463e3d0d60bff4b00462beae6e`). These are verification notes, not a finished guide or runtime playtest. See the [article-by-article ledger](implementation-verification-ledger.json).

## Quick Start

- **Character creation starts with race, class and stat method, then name and confirmation.** The native birth UI offers race, class and a choice of point allocation or rolling. Use option labels, not the demo’s hard-coded key sequence. Human and Warrior exist in the release data. Evidence: [birth stages](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/ui-birth.c#L1656-L1732), [Human](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/p_race.txt#L67-L85), [Warrior](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/class.txt#L136-L160).
- **What to show in a first session on the default text interface.** The manual identifies the player as @ in text mode, i for the pack, e for worn gear and l for looking in the original keyset. Inventory and equipment use UI-only handlers; the world does not take a turn just because those lists were opened. Tiles and the roguelike keyset need separate labels. Evidence: [default text symbols and client assumptions](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/a-quick-demo.rst#L12-L43), [inspection and movement](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/a-quick-demo.rst#L65-L107), [equipment and pack UI handlers](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/ui-game.c#L155-L169), [process_player](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/game-world.c#L945-L995).

Still to verify: Walk through first launch with the supported front ends; capture a pinned screenshot and verify prompts.

## Preparing for Your Adventure

- **Where starter gear and money come from.** The game gives a starting gold amount, outfits the chosen class from its starting item records and deducts item value. Disabling the kit skips eligible non-food and non-light items and reduces retained stack counts to one. The game then tries to equip starting items. Evidence: [starting money](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/player-birth.c#L388-L394), [player_outfit](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/player-birth.c#L605-L666), [Warrior starter item records](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/class.txt#L136-L160).
- **Prepare food, light and a way back before the first descent.** The basic walkthrough shows the general store and fuel purchase. The native manual distinguishes consumable torches and refillable lamps. Selling is a birth option; buying is still available when selling is disabled. Recall is delayed, so it is not an immediate escape. Evidence: [first shopping and descent](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/a-quick-demo.rst#L149-L184), [fuel and light](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/dungeon.rst#L280-L298), [selling and starting kit](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/option.rst#L217-L227), [recall countdown](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/effect-handler-general.c#L1125-L1153).

Still to verify: Verify representative front-end store prompts, novice kit checklist and expected fallback if shopping stock differs.

## Exploration and Progression

- **Stairs and whether a floor will be the same when revisited.** Normally stand on the matching staircase before issuing ascend or descend. Optional autoexplore can navigate to known stairs. The nonpersistent transition path saves the town separately and discards the old dungeon floor; experimental persistent levels follow a different path. Evidence: [do_cmd_go_up and do_cmd_go_down](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/cmd-cave.c#L56-L142), [prepare_next_level](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/generate.c#L1341-L1400), [persistent levels option](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/option.rst#L242-L247).
- **Recall direction, delay and retained progress.** Recall has a countdown. From a dungeon floor it can return the player to town; from town it normally returns to stored recall depth, subject to mode options. Don’t teach this as a guaranteed instant escape or as returning to the same floor layout. Evidence: [recall setup and cancellation](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/effect-handler-general.c#L1103-L1153), [world processing and destination](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/game-world.c#L784-L812).

Still to verify: Verify experience awards and character-level progression separately from dungeon depth; add a worked first-floor route using the original keyset.

## Survival and Strategy

- **Manage recovery and avoid assuming safety while resting.** The Rest command can use a count or stop when resources recover. Code distinguishes full resources, fuller recovery including specified ailments, and partial-resource modes. Disturbances can interrupt repeated actions; don’t equate low or restored HP with safety. Evidence: [Rest command](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/command.rst#L186-L194), [player_resting_complete_special](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/player-util.c#L1495-L1518), [Disturb](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/playing.rst#L257-L283).
- **Teach retreat and basic supplies without presenting old tactics as mandatory.** Use the guide’s broad risk-management advice and supported light, stairs and Recall mechanics. The guide says it was written for 3.5.0; its tactical numbers, suggested depths and gear assumptions are not verified for 4.2.6. Evidence: [guide caveat and general advice](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/guide.rst#L5-L46), [descent, illumination and fuel](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/dungeon.rst#L261-L293), [delayed Recall](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/effect-handler-general.c#L1126-L1152).

Still to verify: Cross-check early danger examples, hunger thresholds and escape consumable advice against 4.2.6, without adding a generic formula tutorial.

## Amulets

- **Native base kinds and fixed artifact definitions.** 17 normal base kinds and five active fixed artifact entries typed amulet are present. No eligible amulet entry was found under the type/item directives in the native ego data. A commented artifact is not an active entry; random artifact generation is a separate mode. Evidence: [amulet kinds](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L2340-L2526), [amulet artifacts](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/artifact.txt#L2265-L2344), [type/item directives](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/ego_item.txt), [ego parser directives](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-init.c#L2593-L2601).

Still to verify: Cross-check final display names, actual availability, activation behavior, generation modes and random-value expressions before publishing.

## Gods

- **A divine magic realm is not a native deity roster.** No deity registry appears in the data initializer or the gamedata tree; the native divine realm specifies Wisdom and prayers. Studying without the choose-spells flag randomly selects an eligible spell from a book, not from a configured god. This is evidence against a gameplay roster, not a claim that no deity is ever mentioned in flavor text. Evidence: [game data parsers](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/init.c#L4345-L4390), [magic realms](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/realm.txt#L9-L32), [study selection](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/cmd-obj.c#L1197-L1255).

Still to verify: Check character creation and other potential deity mechanics before concluding the approved Catalog article has no applicable roster. Do not populate it from another game.

## Miscellaneous Objects

- **The native object type list has no general miscellaneous item type.** The none type has four active records for the pile, unknown item, unknown treasure and curse object. The native initializer explicitly caches them as internal kinds. A generic label in an old glyph legend is not a collector category. Evidence: [base type enumeration](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/list-tvals.h#L1-L40), [none kinds](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L171-L194), [lookup of internal kinds](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/obj-init.c#L3083-L3093).

Still to verify: Check runtime-generated and special objects against other existing Catalog articles before deciding whether any genuine residual entries exist. Keep the approved destination unchanged.

## Amulet base effects

These are property summaries from the [native object definitions](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L2340-L2526), not runtime values or drop odds. Artifact names below identify source records, not exact rendered display strings.

| Kind | Configured properties |
|---|---|
| Wisdom | Raises and sustains Wisdom. |
| Resist Lightning | Lightning resistance. |
| Resist Acid | Acid resistance. |
| Resistance | Fire, acid, lightning and cold resistance. |
| Sustenance | Sustains all five stats, with Hold Life and Slow Digestion. |
| the Magi | Intelligence, searching and armor bonuses, sustained Intelligence, Free Action, See Invisible and blindness protection. |
| ESP | Telepathy. |
| Devotion | Raises and sustains Wisdom, emits light, grants Hold Life and resists darkness, light and fire. |
| Weaponmastery | Attack and Strength bonuses, sustained Strength and Constitution, Free Action, fear protection and disenchantment resistance. |
| Trickery | Dexterity, speed, stealth, searching and infravision bonuses; sustained Dexterity plus nexus and poison resistance. |
| Regeneration | Regeneration. |
| Infravision | Increased infravision. |
| Searching | Improved searching. |
| Teleportation | Teleportation curse, not a reliable manual escape. |
| Slow Digestion | Slow Digestion. |
| Adornment | No mechanical bonus declared in the kind. |
| Inertia | Free Action and a speed penalty. |

Active fixed artifact records: Carlammas, Ingwë, the Dwarves, Elessar and Evenstar. No eligible amulet ego directive appears in the pinned native ego data.

## Scope and next checks

Eleven of the 112 original Phase 1I article destinations now have implementation evidence; 101 await first review. The separately planned Angband Variants Encyclopedia is outside this baseline. No TOC, WordPress, game code or formula design was changed.

Next: check first-floor experience and early escape items; check native amulet name assembly and activation behavior and any residual Catalog items; then trace AngbandOS Commands, Keymaps, Macros and User Preferences across clients.
