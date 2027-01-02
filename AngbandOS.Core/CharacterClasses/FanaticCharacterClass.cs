// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.CharacterClasses;

internal class FanaticCharacterClass : CharacterClass
{
    private FanaticCharacterClass(Game savedGame) : base(savedGame) { }
    protected override (int, bool?, string)[]? ExperienceLevelHasHeavyArmorAndEnhancementBindingTuples => new (int, bool?, string)[]
    {
        (1, null, nameof(FanaticCharacterClassItemEnhancement)),
        (30, null, nameof(FanaticCharacterClassLevel30ItemEnhancement)),
        (40, null, nameof(FanaticCharacterClassLevel40ItemEnhancement)),
    };

    public override string Title => "Fanatic";
    public override bool HasPatron => true;
    public override int MeleeToHit => 66;
    public override int DisarmBonusPerLevel => 7;
    public override int MeleeAttackBonusPerLevel => 35;
    public override int HitDieBonus => 6;
    public override int ExperienceFactor => 35;
    protected override string PrimaryStateAbilityBindingKey => nameof(IntelligenceAbility);
    public override string[] Info => new string[] {
        "Warriors who dabble in INT based Chaos magic. Have a cult",
        "patron who will randomly give them rewards or punishments",
        "as they increase in level. Learn to resist chaos",
        "(at lvl 30) and fear (at lvl 40)."
    };
    public override int SpellWeight => 400;

    public override bool DoesNotGainSpellLevelsUntilFirstSpellLevel => true;

    /// <summary>
    /// Returns "prayer" because the diving casting type uses prayers for magic.
    /// </summary>
    public override string SpellNoun => "prayer";

    /// <summary>
    /// Returns "prayer" because the diving casting type uses prayers.
    /// </summary>
    public override string MagicType => "prayer";

    /// <summary>
    /// Returns false, because the diving casting type does not allow the player to choose which prayer to learn.
    /// </summary>
    public override bool CanChooseSpellToStudy => false;

    /// <summary>
    /// Returns "recite" because the divine casting type recites prayers; as opposed to casting spells.
    /// </summary>
    public override string CastVerb => "recite";

    /// <summary>
    /// Returns true, because the Fanatic class is divine and spellbooks should render as a simple book.
    /// </summary>
    public override bool UseAlternateItemNames => true;

    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) HalfSpellsPerLevelAbilityAndAdjustmentTableBindingKeys =>
        (nameof(IntelligenceAbility), nameof(HalfSpellsPerLevelAdjustmentTable));

    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) ManaAbilityAndAdjustmentTableBindingKeys =>
        (nameof(IntelligenceAbility), nameof(ManaBonusAdjustmentTable));

    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) SpellFailureReductionAbilityAndAdjustmentTableBindingKeys =>
        (nameof(IntelligenceAbility), nameof(SpellFailureReductionAdjustmentTable));

    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) MinimumSpellFailureAbilityAndAdjustmentTableBindingKeys =>
        (nameof(IntelligenceAbility), nameof(SpellMinFailChanceAdjustmentTable));
    public override int MaximumWeight => 30;
    public override int AttackSpeedMultiplier => 4;
    protected override (string?, int)[]? ArtifactBiasAndWeightBindingKeys => new (string?, int)[] { (nameof(ChaosArtifactBias), 1) };
    public override int FromScrollWarriorArtifactBiasPercentageChance => 40;
    public override bool SenseInventoryTest(int level) => (0 != Game.RandomLessThan(80000 / ((level * level) + 40)));
    public override bool DetailedSenseInventory => true;
    protected override string[] AvailablePrimaryRealmBindingKeys => new string[] {
        nameof(ChaosRealm)
    };
}
