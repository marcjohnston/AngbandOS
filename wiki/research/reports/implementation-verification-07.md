# Phase 1I: AngbandOS turns, recovery and progression

Static Game Reference inspection at `e2561327f32da7812f68aa7d0bd98072c6c999db`. This tracks implementation observations, not publication-ready prose or approved formulas.

## Turn Scheduling and Energy

Player turns require enough energy; spending actions debit their own cost. Commands that leave energy use at zero allow the input loop to continue without the same cost as a move. The outer loop processes player, monsters and world, with a separate turn-completed signal.

Evidence: [outer game loop](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L5427-L5478), [player energy threshold](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L5590-L5607), [action resolution](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L5637-L5700).

Next: Trace monster energy ordering and test a free action, full-turn action and lower-cost shot under one scenario.

## Speed

Core derives speed from attributes, searching, food, carried weight, haste and slow among other conditions. Actual computed speed indexes the energy table. The compared visible-only value excludes hidden speed.

Evidence: [derived and displayed speed](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L3424-L3443), [energy gain](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L5599-L5607).

Next: Verify extreme table indexes and current visible scale, and address numeric formulas individually.

## Hunger and Food

The world loop reduces food; regeneration and slow digestion modify consumption. Very low food can reduce regeneration, cause fainting, and eventually produce starvation damage subject to protections. Very high food can affect speed.

Evidence: [food consumption and starvation](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L5894-L5958), [food states](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L12899-L12969), [overfull speed](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L3429-L3436).

Next: Verify food use paths, applicable status strings and edge thresholds; do not substitute native Angband item data.

## Resting and Recovery

The rest command accepts a turn count, a health-and-mana mode, or a fuller recovery mode that also checks selected status effects. Interrupting disturbances can stop it. Rest affects regeneration, but food and some conditions change actual recovery.

Evidence: [rest modes](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Scripts/GameCommandScripts/RestInPlaceScript.cs#L24-L82), [completion and input cancellation](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L5608-L5635), [regeneration conditions](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L5951-L6003), [disturb cancels rest](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L4433-L4449).

Next: Check interruptions and remaining preconditions in behavior; do not claim every ailment disappears on rest.

## Light and Darkness

The light update sums equipped light sources, applies a configured cap to that sum, then compares it with innate glow. The player’s changing light level triggers lighting and monster updates. Surrounding tiles are marked using light level and terrain rules.

Evidence: [equipped lighting and glow](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/FlaggedActions/UpdateTorchRadiusFlaggedAction.cs#L30-L60), [light spread](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/FlaggedActions/UpdateLightFlaggedAction.cs#L18-L96).

Next: Trace refueling, expiration and where ambient map light differs from carried light.

## Visibility

The visibility helper rejects blindness, accepts player-lit tiles, and otherwise checks whether a tile is both in view and lit, with extra handling for impassable tiles. The simpler map-view flag alone does not guarantee illuminated vision. Creature visibility and projectile eligibility have distinct checks.

Evidence: [PlayerCanSeeBold and map visibility](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L14205-L14236), [monster target eligibility](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L11796-L11814).

Next: Trace map memory, invisibility, telepathy and sensing separately before documenting what the player can see.

## Searching

Search checks nearby tiles for hidden traps, secret doors and trapped chests. Lack of light, blindness, confusion or hallucination can reduce success. Moving can invoke the same search routine when search mode is on or a perception check succeeds.

Evidence: [nearby discovery](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Scripts/UniversalScripts/SearchScript.cs#L20-L83), [movement and perception](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L8548-L8569), [toggle search mode](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Scripts/UniversalScripts/ToggleSearchScript.cs#L17-L22).

Next: Verify installed command bindings and consequences of auto-search; do not assume passive adjacency always reveals doors.

## Experience

Gaining experience adds points and triggers a level eligibility check. The check bounds current and maximum totals; thresholds depend on the configured progression table and character multiplier, not dungeon-floor number.

Evidence: [GainExperience](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L12695-L12703), [experience bounds and level checks](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L12469-L12507).

Next: Check experience earnings, drains and recovery from concrete source paths and review thresholds individually.

## Character Advancement

A point total can move character level up or down. Both paths schedule changes to life, mana, spells and bonuses. Some first-time-level rewards or mutation handling are conditional; do not generalize them to all characters.

Evidence: [level adjustments and conditional rewards](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L12493-L12539).

Next: Trace permitted rewards, class-specific unlocks and exact level handling, then verify in play.

## Death

After damage, the examined core path tests for health below zero. Conditional protections can prevent death; otherwise it records the cause, clears the winner flag and marks the player dead. This does not establish every possible instant-death path or the subsequent save and score behavior.

Evidence: [TakeHit death and warning branches](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L13066-L13120), [state checks in outer game processing](https://github.com/marcjohnston/AngbandOS/blob/e2561327f32da7812f68aa7d0bd98072c6c999db/AngbandOS.Core/Game.cs#L5442-L5468).

Next: Verify all death entry paths and post-death persistence, including front-end results and score behavior.

48 of 112 destinations now have recorded evidence. No WordPress, TOC, game code or calculation design changes.
