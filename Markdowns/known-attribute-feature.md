# Known Attribute Feature

## Purpose

The Known Attribute feature provides an equipment attribute set that reflects what the player is allowed to know about equipped items. It supports displaying equipment-derived bonuses without exposing attributes that belong to unidentified items.

The feature does not replace the player's actual attribute calculations. `PlayerAttributeSet` and `EquipmentAttributeSet` continue to represent actual gameplay values. `KnownAttributeSet` is the filtered equipment attribute set intended for known/display-oriented calculations.

The framework defines the attribute and its general behavior. Any override in the GamePack section below is local configuration, not the vanilla Angband Catalog or the framework-wide default.

## Configuration

The policy is configured on `SummationAttributeGameConfiguration` through the `MergeWhenItemUnknown` property.

- The default is `true`. An attribute from an unknown equipped item is merged into `KnownAttributeSet`.
- When set to `false`, an attribute from an unknown equipped item is omitted.
- When an item is known, all of its attributes are merged regardless of this setting.

The property belongs to the configuration model, not to a hard-coded runtime attribute rule. The runtime `SummationAttribute` receives the configured value and the runtime `Attribute` exposes that value for aggregation.

### Cthangband GamePack configuration

These three attributes override the default and do not merge when their item is unknown:

- `MeleeToHitAttribute`
- `ToDamageAttribute`
- `BonusArmorClassAttribute`

All other summation attributes retain the default unless their configuration explicitly overrides it. In particular, the six ability modifiers remain included from unknown equipment.

## Building the known attribute set

During `Game.BuildPlayerEffectiveAttributeSets`, each equipped item's effective attributes are merged into `KnownAttributeSet` using `MergeItemAttributeSet`.

For each attribute:

1. If the item is known, merge the attribute.
2. If the item is unknown, merge it only when its configured `MergeWhenItemUnknown` value is `true`.

The existing sets serve different purposes:

- `EquipmentAttributeSet` contains all equipment attributes, including attributes from unknown items.
- `KnownEquipmentAttributeSet` contains attributes from known equipment only.
- `KnownAttributeSet` contains known equipment attributes plus those configured to merge from unknown equipment.

The known set is equipment-derived. It is not a replacement for the complete player attribute set or for non-equipment combat modifiers.

## Render-screen verification

The migration verification runs only from `RenderCharacterScript.ExecuteScript`. It does not run while the game builds or updates its effective attribute sets.

The render check compares the new `KnownAttributeSet` against the existing equipment sources that currently define the corresponding character-screen values:

| Attributes | Existing source | Expected relationship |
|---|---|---|
| `BonusCharismaAttribute`, `BonusConstitutionAttribute`, `BonusDexterityAttribute`, `BonusIntelligenceAttribute`, `BonusStrengthAttribute`, `BonusWisdomAttribute` | `EquipmentAttributeSet` | Must match, because these attributes merge from unknown items by default. |
| `MeleeToHitAttribute`, `ToDamageAttribute`, `BonusArmorClassAttribute` | `KnownEquipmentAttributeSet` | Must match, because these attributes are excluded from unknown items. |

A mismatch throws an `InvalidOperationException` identifying the attribute and both values. These comparisons validate the equipment-derived attribute contributions. They do not compare the complete displayed attack, damage, or armor totals, which also contain non-equipment effects and other calculations.

Once the render verification has remained clean, the relevant render calculations can be migrated to use `KnownAttributeSet` without changing the existing gameplay calculations.

## Implementation corrections

The final implementation incorporates these corrections to the initial implementation:

- The setting was moved into configuration as `MergeWhenItemUnknown`; it is not a hard-coded policy on the generic runtime attribute.
- The final property name is `MergeWhenItemUnknown`, replacing the earlier `IncludeWhenItemUnknown` name.
- The Cthangband configuration overrides are on `MeleeToHitAttribute`, `ToDamageAttribute`, and `BonusArmorClassAttribute`.
- Verification is performed only by the character render screen. It is not performed in `BuildPlayerEffectiveAttributeSets` or during ordinary game updates.
- The verification preserves the existing display behavior and throws only when the new known equipment aggregate differs from the corresponding existing equipment aggregate.
