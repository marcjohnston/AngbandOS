# Phase 1I: AngbandOS economy, items, monsters and persistence

Static inspection at cb90ca9b9e8320abe769f8932c193f8caa3b242b. Findings are implementation evidence, not runtime playtests or formula approvals.

## Economy

Picking up gold credits the player balance. Buying debits affordable negotiated prices; selling credits gold only in the configured buying path. Do not import the native no-selling economy.

Evidence: [gold pickup](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L8609-L8618), [purchase](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/PurchaseStoreItemScript.cs#L89-L119), [sale](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/SellScript.cs#L93-L110).

Next: Trace valuation, home storage and non-shop exchanges.

## Inscriptions

Inscription is persisted, can appear in descriptions, and can prevent stacking when notes differ. The code does not establish an editable-note command or native command prevention syntax.

Evidence: [persistence](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Item.cs#L20-L29), [stack comparison](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Item.cs#L976-L987), [display](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Item.cs#L1032-L1063).

Next: Find any user entry point and prove which syntax, if any, affects inputs.

## Item Enhancements

Configured enhancements generate attribute sets and may bind extra enhancement choices. Item generation can enchant the base item; named rare items are not the whole enhancement system.

Evidence: [attribute generation](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Singletons/ItemEnhancement.cs#L53-L127), [enchantment call](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L3109-L3121).

Next: Verify precedence, eligibility and repeated effects on one attribute.

## Item Generation

Factory depth and chance records build allocation tables. Making an object can attempt a fixed artifact, otherwise a suitable factory is chosen and the item enchanted and assigned stack size.

Evidence: [allocation table](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L5482-L5518), [MakeObject](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L3055-L3121).

Next: Trace floor, rewards, chests and shops separately; examine the fixed-artifact retry TODO.

## Item Rarity

Availability is shaped by depth, chance and special branches. Fixed artifacts have separate rarity and created-instance checks. The rare label is a keyed enhancement property, not necessarily a drop probability.

Evidence: [depth allocation](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L5482-L5499), [fixed artifact selection](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L3057-L3095), [rare label](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Item.cs#L1228-L1228).

Next: Verify alternate generation and each flag's meaning.

## Items

An item instance has its own state and factory-configured behavior; actual item mechanics depend on context, including pack, ground and equipment. Item family is not an equipped slot.

Evidence: [item state](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Item.cs#L15-L56), [factory bindings](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Item.cs#L236-L269), [context-specific updates](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Item.cs#L332-L344), [equipment and inventory totals](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L3290-L3330).

Next: Verify player-facing examples, especially items with multiple use methods.

## Magical Devices

Device capability derives from attributes, level and Intelligence and feeds a device test. Wands, staffs and rods have separate paths; capability does not replace charge or cooldown checks.

Evidence: [capability](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L3410-L3412), [device test](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L1820-L1841), [wand](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/AimWandScript.cs#L17-L103), [staff](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/UseStaffScript.cs#L17-L108), [rod](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/ZapRodScript.cs#L68-L105).

Next: Check charges, mana substitution and cooldown behavior in each path.

## Messages and Notifications

The game log combines identical consecutive nonblank messages into repeat counts, batches recent messages to notify the client, and bounds log length when configured. An overlay reads stored history.

Evidence: [logging and repeats](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L2565-L2621), [batches and limits](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L2628-L2667), [recall](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/MessagesScript.cs#L17-L48).

Next: Verify exact displayed warnings, persistence and Web rendering.

## Monster Behavior

Monster processing checks readiness and awareness. Noise and aggravation affect sleeping monsters; those that remain asleep do not act further in that turn. Choosing movement and attacks is a later decision.

Evidence: [actor processing](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L9919-L9987), [sleep processing](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Monster.cs#L633-L691), [spell decisions](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Monster.cs#L3210-L3238).

Next: Reproduce pursuit, retreat and special movement, including the scent caveat.

## Monster Drops

Monster death releases carried objects and stolen gold before using configured generation flags. Observed drops can update lore. No listed flag proves a creature will always drop treasure.

Evidence: [carry release and loot flags](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L4834-L4908), [drop generation and lore](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L4914-L4964).

Next: Verify clones, summons and guardian exceptions and check each relevant probability separately.

## Monster Knowledge

Core saves per-race observations such as blows, spells, deaths and drops. Waking a visible monster and seeing treasure can feed this knowledge. It is separate from the actual monster definition.

Evidence: [saved lore](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/MonsterKnowledge.cs#L32-L64), [waking observations](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Monster.cs#L659-L682), [drop lore](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L4836-L4854).

Next: Verify how knowledge is displayed and persists between characters.

## Quests

The current engine initializes fixed dungeon-guardian quests and random quests. The active check matches dungeon and depth. In the examined guardian death path, meeting the kill target can place stairs or invoke victory. Not the vanilla fixed two-quest sequence.

Evidence: [active quest check](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L12185-L12199), [initialization](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L12207-L12252), [kill check](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L4914-L4922), [completion branch](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L4965-L4996).

Next: Check acceptance, progress UI, failure and any edge conditions.

## Races

Birth selects from registered AngbandOS races. Configured level-eligible race enhancements are generated for birth and can contain game-long random choices. Do not import this roster into the native Catalog.

Evidence: [race selection](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/BirthStages/RaceSelectionBirthStage.cs#L126-L145), [race enhancement selection](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Singletons/Race.cs#L51-L85).

Next: Verify traits, race changes and interactions with class and mutations.

## Resistance

The fire path treats immunity, vulnerability, permanent resistance and timed resistance separately. Inventory damage has its own checks. Do not generalize a single fire calculation to all damage types.

Evidence: [fire damage](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L7098-L7125), [attack dispatch](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/AttackEffects/FireAttackEffect.cs#L15-L22).

Next: Trace other elements individually and verify exceptions.

## Save and Restore

Game creation can use saved state or replay data in separate paths. Saved state is structured and keyed; replay queues recorded steps with a starting seed. This does not establish how a Web user triggers save or recovery.

Evidence: [saved state](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L205-L240), [construction paths](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L391-L438), [restore initialization](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/GameStateBag/RestoreGameState.cs#L41-L67).

Next: Verify Web persistence, version compatibility and live reload/recovery.

## Saving Throws

Saving-throw skill receives attribute, level and Wisdom contributions, with an anti-magic conditional in this path. Some nexus effects check saving throws; that does not establish that all status attacks do.

Evidence: [skill derivation](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L3406-L3409), [nexus checks](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L6337-L6373).

Next: Trace eligible and ineligible effects and review each formula individually.

## Stealth

Stealth contributes to noise passed into monster processing. Sleep/wake checks use that noise plus separate distance and aggravation effects. Stealth is not invisibility.

Evidence: [stealth bounds](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L3413-L3421), [noise](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L9919-L9926), [sleep and wake](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Monster.cs#L633-L689).

Next: Verify what changes stealth and how noise interacts with perception and movement.

## Stores

Store commands are matched by configured keys and gated by store factory permissions. A store that buys items can pay and may identify them; these are conditional properties, not guarantees for every location.

Evidence: [dispatch and gating](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Models/Store.cs#L324-L361), [buy and identify controls](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/SellScript.cs#L93-L110), [transfer](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/PurchaseStoreItemScript.cs#L89-L119).

Next: Check stock lifecycle, home/storage distinctions and Web transaction prompts.

The ledger now has evidence for 112 of 112 gameplay destinations. No TOC, code, configuration or WordPress changes.
