// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

/// <summary>
/// Game-wide ability rules. Scores use tenths, while bonuses in existing gamepacks
/// use whole points. Classic numeric scores are confined to legacy data and rules.
/// </summary>
internal sealed class AbilityScoreRules
{
    public const int Step = 10;
    private const int ClassicThreshold = 18;
    public const int ClassicThresholdLinear = ClassicThreshold * Step;

    public int Minimum { get; }
    public int MaximumInnate { get; }
    public int MaximumEffective { get; }
    public AbilityScoreFormatter Formatter { get; }

    public AbilityAdjustmentTable CharismaPriceAdjustment { get; }
    public AbilityAdjustmentTable ConHealthBonus { get; }
    public AbilityAdjustmentTable ConRecoverySpeed { get; }
    public AbilityAdjustmentTable DexArmorClassBonus { get; }
    public AbilityAdjustmentTable DexAttackBonus { get; }
    public AbilityAdjustmentTable DexAttackSpeedComponent { get; }
    public AbilityAdjustmentTable DexDisarmBonus { get; }
    public AbilityAdjustmentTable DexTheftAvoidance { get; }
    public AbilityAdjustmentTable HalfSpellsPerLevel { get; }
    public AbilityAdjustmentTable IntDisarmBonus { get; }
    public AbilityAdjustmentTable IntUseDeviceBonus { get; }
    public AbilityAdjustmentTable ManaBonus { get; }
    public AbilityAdjustmentTable SpellFailureReduction { get; }
    public AbilityAdjustmentTable SpellMinFailChance { get; }
    public AbilityAdjustmentTable StrAttackBonus { get; }
    public AbilityAdjustmentTable StrAttackSpeedComponent { get; }
    public AbilityAdjustmentTable StrCarryingCapacity { get; }
    public AbilityAdjustmentTable StrDamageBonus { get; }
    public AbilityAdjustmentTable StrDiggingBonus { get; }
    public AbilityAdjustmentTable StrMaxWeaponWeight { get; }
    public AbilityAdjustmentTable WisSavingThrowBonus { get; }

    public AbilityScoreRules(GameConfiguration config)
    {
        Minimum = config.MinimumAbilityScore;
        MaximumInnate = config.MaximumInnateAbilityScore;
        MaximumEffective = config.MaximumEffectiveAbilityScore ?? int.MaxValue;
        if (Minimum < 0 || MaximumInnate < Minimum || MaximumEffective < Minimum)
            throw new ArgumentException("Ability limits must be nonnegative and each maximum must be at least the minimum.");
        Formatter = new AbilityScoreFormatter(config);

        CharismaPriceAdjustment = new(config.CharismaPriceAdjustmentRanges, nameof(config.CharismaPriceAdjustmentRanges));
        ConHealthBonus = new(config.ConHealthBonusRanges, nameof(config.ConHealthBonusRanges));
        ConRecoverySpeed = new(config.ConRecoverySpeedRanges, nameof(config.ConRecoverySpeedRanges));
        DexArmorClassBonus = new(config.DexArmorClassBonusRanges, nameof(config.DexArmorClassBonusRanges));
        DexAttackBonus = new(config.DexAttackBonusRanges, nameof(config.DexAttackBonusRanges));
        DexAttackSpeedComponent = new(config.DexAttackSpeedComponentRanges, nameof(config.DexAttackSpeedComponentRanges));
        DexDisarmBonus = new(config.DexDisarmBonusRanges, nameof(config.DexDisarmBonusRanges));
        DexTheftAvoidance = new(config.DexTheftAvoidanceRanges, nameof(config.DexTheftAvoidanceRanges));
        HalfSpellsPerLevel = new(config.HalfSpellsPerLevelRanges, nameof(config.HalfSpellsPerLevelRanges));
        IntDisarmBonus = new(config.IntDisarmBonusRanges, nameof(config.IntDisarmBonusRanges));
        IntUseDeviceBonus = new(config.IntUseDeviceBonusRanges, nameof(config.IntUseDeviceBonusRanges));
        ManaBonus = new(config.ManaBonusRanges, nameof(config.ManaBonusRanges));
        SpellFailureReduction = new(config.SpellFailureReductionRanges, nameof(config.SpellFailureReductionRanges));
        SpellMinFailChance = new(config.SpellMinFailChanceRanges, nameof(config.SpellMinFailChanceRanges));
        StrAttackBonus = new(config.StrAttackBonusRanges, nameof(config.StrAttackBonusRanges));
        StrAttackSpeedComponent = new(config.StrAttackSpeedComponentRanges, nameof(config.StrAttackSpeedComponentRanges));
        StrCarryingCapacity = new(config.StrCarryingCapacityRanges, nameof(config.StrCarryingCapacityRanges));
        StrDamageBonus = new(config.StrDamageBonusRanges, nameof(config.StrDamageBonusRanges));
        StrDiggingBonus = new(config.StrDiggingBonusRanges, nameof(config.StrDiggingBonusRanges));
        StrMaxWeaponWeight = new(config.StrMaxWeaponWeightRanges, nameof(config.StrMaxWeaponWeightRanges));
        WisSavingThrowBonus = new(config.WisSavingThrowBonusRanges, nameof(config.WisSavingThrowBonusRanges));
    }

    public int ApplyBonus(int innate, int wholePoints) =>
        (int)Math.Clamp(innate + (long)wholePoints * Step, (long)Minimum, MaximumEffective);

    public int ClampInnate(int score) => Math.Clamp(score, Minimum, MaximumInnate);

    public static int RoundUp(long score) => (int)((score + Step - 1) / Step);

    // Classic 18/01 is encoded as 19 in birth data, old saves and rule inputs.
    public static int FromClassic(int score) =>
        score <= ClassicThreshold ? checked(score * Step) : checked(ClassicThresholdLinear + (score - ClassicThreshold));

    public static int ToClassic(int score) =>
        score <= ClassicThresholdLinear ? RoundUp(score) : ClassicThreshold + (score - ClassicThresholdLinear);

    public int TimeDrain(int score) =>
        ClampInnate(FromClassic((int)((long)ToClassic(score) * 3 / 4)));
}
