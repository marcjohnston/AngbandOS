# Phase 1I: Item and combat foundations in AngbandOS

Static core implementation inspection at `e2561327f32da7812f68aa7d0bd98072c6c999db`. These are Game Reference findings, not vanilla Catalog entries, runtime tests, or approval of mathematical changes.

## Inventory

The pack attempts to merge a compatible stack before looking for a new slot. Different factories, effective attribute sets, known status, closed containers, and certain differing consumable or charge values block stacking. If no merge is available, insertion sorts the item and can fail when the pack is full.

Evidence: [InventoryCarry](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L13228-L13299), [CanAbsorb](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Models/Item.cs#L913-L957).

Next: Verify exact usable capacity in play, pickup rules, weight effects and overflow; do not infer capacity from the raw slot list.

## Equipment

The command filters eligible gear, chooses a compatible container, takes one item from its stack, and attempts to remove the old item if needed. It refuses to replace cursed gear and can ask for confirmation on already-known cursed gear. Equipment properties contribute to actual player attributes.

Evidence: [ExecuteScript](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Scripts/WieldScript.cs#L46-L162), [equipment attribute merging](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L3283-L3330).

Next: Check intended versus observed overflow and replacement in full containers, plus any item-specific exceptions.

## Attributes

Core merges class, race, mutations and equipped attributes for the player. Pack item attributes are aggregated separately from worn effects, and equipment also merges into inventory totals. The known view uses a separate attribute filter rather than granting or withholding the actual effect.

Evidence: [BuildPlayerEffectiveAttributeSets](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L3266-L3331), [MergeItemAttributeSet](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/AttributeSets/EffectiveAttributeSet.cs#L114-L126).

Next: Trace timed effects and derived attribute displays; do not use native numerical tables as AngbandOS values.

## Item Identification

Ordinary identification makes the kind’s flavor known and marks the chosen item known. Full identification also marks detailed knowledge and invokes an attribute list assembled via identification rules. Both can trigger additional updates; carried items configured for automatic destruction can be removed, with extra conditions in the full script.

Evidence: [ordinary identify](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Scripts/IdentifyItemScript.cs#L30-L60), [full identify](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Scripts/IdentifyItemFullyScript.cs#L28-L60), [IdentifyFully](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Models/Item.cs#L1172-L1213).

Next: Trace which spells or consumables call these scripts and verify actual player messages and edge cases.

## Item Knowledge

Flavor awareness is held on the item factory; a specific item is known if explicitly identified, or if it has Easy Know and its flavor is known. Equipped attributes may still affect actual behavior while hidden in the known view; the merge allows only attributes configured to show for unknown items.

Evidence: [IsFlavorAware](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Models/Item.cs#L292-L301), [IsKnown](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Models/Item.cs#L1215-L1226), [known equipment views](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L3297-L3321), [MergeItemAttributeSet](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/AttributeSets/EffectiveAttributeSet.cs#L114-L126).

Next: Verify in-game display categories and what sensing, store purchase or use reveals. Do not import a native rune system as established AngbandOS behavior.

## Cursed Items

Take Off and replacement reject cursed equipped gear. The curse-removal routine scans equipped items, skips permanent curses and allows heavy curses only when requested by the caller. The examined routine does not establish the upstream fragility and breakage rule.

Evidence: [Take Off](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Scripts/UniversalScripts/TakeOffScript.cs#L18-L42), [replacement guards](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Scripts/WieldScript.cs#L103-L126), [RemoveCurseAux](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L7689-L7709).

Next: Confirm which effects expose each removal option, plus any distinct random curse side effects; do not claim all curse behavior is verified.

## Armor

The player’s base armor class and actual bonus are accumulated separately. Dexterity, certain temporary effects and applicable empty equipment containers can contribute to the actual bonus. The known bonus removes bonuses from equipment that is not known. Monster armor is used as a hit threshold, with distinct melee and ranged paths.

Evidence: [base and bonus armor class](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L3445-L3477), [melee attack roll](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L9745-L9764), [ranged attack roll](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L9050-L9074).

Next: Trace incoming physical damage mitigation independently of accuracy and check displays without treating unverified values as universal.

## Melee

The melee command uses melee skill and appropriate attack modifiers, spends a full turn and may make multiple attacks during that turn. It checks hits per attack and has separate ordinary unarmed, weapon, martial-arts and mutation handling.

Evidence: [natural mutation attack](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L8655-L8689), [main melee sequence](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L8752-L8818), [melee hit resolution](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L9745-L9764).

Next: Check unarmed, weapon, special and natural attack branches separately. Review any damage or accuracy formula individually.

38 of the 112 original destinations now have implementation evidence. No code, TOC, or WordPress edits.
