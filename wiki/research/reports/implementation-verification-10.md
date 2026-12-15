# Phase 1I: AngbandOS exploration, terrain, targeting and timers

Static inspection at cb90ca9b9e8320abe769f8932c193f8caa3b242b. Findings are implementation evidence, not runtime playtests or formula approvals.

## Digging and Mining

Tunneling consumes energy and branches by terrain; trees and pillars use separate checks. Success may replace the tile, while a failure can allow repetition. Generic removal behavior does not prove every tile is mineable.

Evidence: [tree and pillar tunneling](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L9526-L9558), [other terrain and post-tunnel checks](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L9643-L9659).

Next: Trace tool contributions, mined treasure, and non-tunnelable surfaces.

## Disarming

The disarm command routes chests and floor traps to different handlers. Floor traps use current disarming capability and vision/confusion adjustments. A failure can either permit a retry or set off the trap. Chest opening can also use disarming ability for locks.

Evidence: [route floor and chest disarming](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/GameCommandScripts/DisarmScript.cs#L24-L68), [floor disarm outcomes](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L8168-L8212), [chest lock check](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/GameCommandScripts/OpenScript.cs#L60-L105).

Next: Check other lock types, repeat semantics and trigger cases.

## Doors

Opening checks for a visible door or chest, and a creature can obstruct the attempt. Hidden door discovery replaces the secret tile with one of several configured door tiles. A jammed door is not handled as an ordinary lock.

Evidence: [door eligibility](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/GameCommandScripts/OpenScript.cs#L43-L59), [jam and lock checks](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L9679-L9710), [secret door replacement](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L14257-L14270), [close action](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/GameCommandScripts/CloseScript.cs#L57-L86).

Next: Verify close, force and lock behavior for each terrain state; audit the unusual lock-level branch before documenting it.

## Dungeon Feelings

Danger and treasure are generated separately; the treasure pass evaluates objects, including an early special result for fixed enhancements. The display can combine ratings or show an override. The source includes the British-spelled fragment `what meagre pickings...`; expected spelling is `meager`. Flag as a source-level spelling defect pending a live observation.

Evidence: [treasure assessment](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/StandardDungeonGenerator.cs#L1077-L1137), [rating conversion](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/StandardDungeonGenerator.cs#L2868-L2912), [feeling message composition](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/SayFeelingScript.cs#L19-L77).

Next: Confirm presentation timing and whether the exact sourced fragment is rendered in Web.

## Dungeon Generation and Layout

The standard generator chooses town or wilderness at surface depth, and calls the dungeon generator below the surface. Quest and maximum depths can constrain staircase decisions. No native room or stair guarantees were assumed.

Evidence: [stair constraints](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/StandardDungeonGenerator.cs#L474-L491), [level generation dispatch](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/StandardDungeonGenerator.cs#L2846-L2866), [dungeon and quest checks](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/StandardDungeonGenerator.cs#L85-L162).

Next: Trace room and corridor construction, regeneration vs persistence, and other generators.

## Line of Sight

The line-of-sight check uses terrain's BlocksLos flag for intervening tiles; projectile reachability is a distinct path test with different flags. Visibility and illumination remain another layer.

Evidence: [line-of-sight checks](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L13840-L13875), [terrain opacity](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L14365-L14368), [projectable path](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L14238-L14255).

Next: Test diagonals, corners and exceptional terrain in representative rooms.

## Map Knowledge

A tile can be in view without being remembered. The map observation path uses blindness, illumination and terrain state to decide whether to memorize terrain and mark items noticed; the view updater calls that observation path.

Evidence: [NoteSpot](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L14047-L14090), [observe updated tiles](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/FlaggedActions/UpdateViewFlaggedAction.cs#L405-L416), [overview map entry](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/ViewMapScript.cs#L17-L47).

Next: Trace what is cleared after leaving a level, and distinguish overview scale from map memory.

## Movement

An attempted move can turn into melee, disarming or a blocked action before position changes. A successful move updates scent, light, view and distance, then handles item pickup or tile activation.

Evidence: [contact and obstacles](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L8308-L8355), [position update and tile interaction](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L8548-L8593).

Next: Verify movement cost, special mobility rules and client input separately.

## Perception

Passive perception can call the active search routine after movement. The roll combines the current perception attribute with a configured minimum; it is not a blanket promise that nearby traps are automatically revealed.

Evidence: [perception roll](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L1080-L1086), [movement invokes search](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L8558-L8569).

Next: Trace other awareness checks without blending perception, visibility and searching.

## Running

Starting a run checks the selected direction, then initializes navigation. Continuing applies the next-step checks, spends movement energy and stops if disturbed. Leaving a detected-trap area can interrupt a run.

Evidence: [RunOneStep](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L9115-L9148), [detection boundary](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L8531-L8546).

Next: Verify detected obstacles, intersections and stop conditions in a live run.

## Targeting

A valid monster target requires visibility, a projectable path, and no hallucination. Coordinate targets and monster targets are distinct; a stored monster is checked again when resolving its location.

Evidence: [monster versus location selection](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L11619-L11637), [target eligibility](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L11796-L11814), [target revalidation](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Targets/MonsterTarget.cs#L17-L29).

Next: Verify deaths, disappearing targets and path obstructions for different attack effects; keep keys in AngbandOS Web.

## Terrain

Passability comes from the tile type; creature occupancy is tested separately. Blocking sight is another tile property. Therefore walkability, opacity and attack reach are not interchangeable.

Evidence: [passability and occupancy](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L13805-L13813), [terrain opacity](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L14365-L14368), [projectable path](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L14238-L14255).

Next: Verify doors, water and special tiles with concrete examples.

## Timed Effects

The base timer clamps duration, checks rate changes and can notify on starting or ending. Active timers are decremented in world processing. Special timers can have their own behavior; do not promise that reapplying always stacks the same way.

Evidence: [timer changes and notices](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Singletons/Timer.cs#L142-L169), [base countdown](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Singletons/Timer.cs#L191-L197), [world timer iteration](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L6004-L6014).

Next: Check common effect subclasses and reapplication, intensity and expiry independently.

## Towns

Town configuration binds a town to a dungeon and configured store factories, then initializes stock in store instances. Surface level generation distinguishes a town from surrounding wilderness.

Evidence: [bind dungeon and initialize stores](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Singletons/Town.cs#L94-L133), [surface location dispatch](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/StandardDungeonGenerator.cs#L2846-L2859).

Next: Check facilities and travel mechanics without assuming a fixed town roster.

## Traps

Detect Traps marks the current panel and can reveal traps; it is distinct from ordinary movement. A hidden trap stepped on can be instantiated and triggered; a known trap can trigger after failed or bypassed disarming.

Evidence: [panel detection](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L6593-L6619), [normal walking disarm](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L8347-L8353), [stepped-on trap activation](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L8579-L8592).

Next: Verify individual trap triggers and player immunities; do not claim detected areas stay safe after new traps appear.

## Wilderness

Overworld regions hold a seed, town/dungeon associations and road data. Surface generation chooses a wilderness scene when no town is attached to the current region. This is AngbandOS behavior, not a feature promised by the vanilla beginner guide.

Evidence: [region initialization](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L5133-L5147), [town and dungeon assignments](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L5175-L5187), [wilderness generation dispatch](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/StandardDungeonGenerator.cs#L2846-L2859).

Next: Trace region-to-region travel, constraints and map display.

The ledger now has evidence for 94 of 112 gameplay destinations. No TOC, code, configuration or WordPress changes.
