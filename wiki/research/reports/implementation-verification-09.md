# Phase 1I: AngbandOS character setup, powers and combat entry points

Static inspection at cb90ca9b9e8320abe769f8932c193f8caa3b242b. Findings are implementation evidence, not runtime playtests or formula approvals.

## Abilities

The power menu checks confusion, then offers a configured racial power and activatable mutations where present. It supports listing, cancel and uppercase selection confirmation. Pet dismissal is also offered but is not an ability.

Evidence: [power list](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/MutantPowerScript.cs#L31-L89), [selection and cancellation](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/MutantPowerScript.cs#L90-L161).

Next: Verify individual action costs and restrictions.

## Ability Scores

The ability state holds an innate score and innate maximum, bonuses, and adjusted current and maximum scores. Core applies attribute-derived bonuses and updates lookup indexes. Do not substitute the native Angband five-score roster.

Evidence: [ability state](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Abilities/Ability.cs#L45-L95), [ability score calculation](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L3479-L3511).

Next: Trace drain, restore, sustain and actual rendered labels.

## Casting

Default spellbook casting checks eligibility, light and confusion, then selects a usable book and spell. An insufficient-mana attempt needs confirmation and can cause exhaustion. Success and failure have separate handlers; anti-magic is handled before class casting.

Evidence: [anti-magic guard](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/CastScript.cs#L17-L29), [CastSpell](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Singletons/CharacterClass.cs#L89-L179).

Next: Check mentalism and class exceptions independently.

## Character Classes

The birth selector enumerates registered classes and their attribute and skill summaries. Class attributes contribute alongside race and mutations, and class casting may override the default spellbook path.

Evidence: [class selection and summaries](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/BirthStages/CharacterClassSelectionBirthStage.cs#L76-L129), [class attributes](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L3271-L3281), [casting dispatch](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Singletons/CharacterClass.cs#L80-L89).

Next: Verify starter items and class-specific progression against current bindings.

## Character Creation

AngbandOS offers Choose, Random and Re-use. Choice proceeds to configured class selection; race selection checks the selected class’s realm options. New-game setup runs birth stages and initializes quests, flavor state and outfit before world creation.

Evidence: [creation modes](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/BirthStages/IntroductionBirthStage.cs#L60-L75), [random and previous branches](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/BirthStages/IntroductionBirthStage.cs#L117-L152), [race and realms](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/BirthStages/RaceSelectionBirthStage.cs#L126-L165), [game initialization](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L4182-L4206).

Next: Verify all confirmation, name and stat stages in a live Web birth flow.

## Character Status and Information

The character overlay renders identity/history, scores, essentials and skills. It supports renaming and Escape to close. A known-attribute consistency check is distinct from what a player actually sees in Web.

Evidence: [character overlay](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/ViewCharacterScript.cs#L19-L56), [character sheet sections](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/RenderCharacterScript.cs#L16-L26).

Next: Reconcile overlay fields with always-visible status and Web rendering.

## Combat

Movement into a hostile occupied square invokes melee. Melee may attempt multiple hits in one turn. Melee and projectiles use separate hit checks; applying damage is a later step.

Evidence: [contact and melee dispatch](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L8308-L8345), [main melee loop](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L8756-L8774), [ranged hit check](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L9050-L9074), [damage application](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L14795-L14803).

Next: Trace hit, damage, fear and retreat separately.

## Damage

Player damage goes through invulnerability and timed mitigation before health is changed in the examined path. Monster damage subtracts applied damage; the attack’s hit eligibility is not equivalent to damage mitigation.

Evidence: [player mitigation](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L13053-L13086), [monster damage and threshold](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L14795-L14803).

Next: Trace elemental and armor mitigation by damage source; review one formula at a time.

## Fighting

Melee skill and attack bonuses feed close-combat accuracy. The melee check treats visibility and built-in hit/miss cases differently from the ranged check.

Evidence: [melee skill use](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L8756-L8774), [melee hit resolution](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L9745-L9764).

Next: Verify class/race contributions; review the formula individually.

## Gods

AngbandOS persists patron and favor state. A static issue: the AddFavor loop writes the selected god in both branches, so do not describe it as reducing each rival’s favor. This does not imply a native Angband deity roster.

Evidence: [favor state and adjustment](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Singletons/God.cs#L9-L49), [favor changes and decay](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L15990-L16022).

Next: Trace which actions alter favor and reproduce the loop behavior before authoring.

## Help

Core has a command-list overlay with static labels. The ShowManual method is empty at this pin even though the birth stage calls it. Do not advertise that hook as a working help manual.

Evidence: [command-list overlay](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/ListCommandsScript.cs#L20-L90), [empty manual hook](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L10330-L10332), [birth help call](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/BirthStages/IntroductionBirthStage.cs#L48-L55).

Next: Confirm live Web help routes and match labels to registered commands.

## Input

Core prioritizes synthetic keystrokes when enabled, can record console input for replay, and handles count prefixes and mappings before configured dispatch.

Evidence: [character queue and replay recording](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L1540-L1570), [command preprocessing](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L10240-L10325), [dispatch](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L7714-L7730).

Next: Test prompt cancellation and normalization in the Web client.

## Mutations and Racial Powers

The activation list depends on race and active mutations. A racial-power dispatcher resolves race-and-class-specific configuration before a race-only fallback. Core can also trigger a starting mutation during player processing.

Evidence: [activation candidates](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UniversalScripts/MutantPowerScript.cs#L48-L89), [race/class override](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Scripts/UseRacialPowerScript.cs#L9-L28), [starting mutation](https://github.com/marcjohnston/AngbandOS/blob/cb90ca9b9e8320abe769f8932c193f8caa3b242b/AngbandOS.Core/Game.cs#L5590-L5597).

Next: Trace acquired, lost and passive mutations separately.

The ledger now has evidence for 78 of 112 gameplay destinations. No TOC, code, configuration or WordPress changes.
