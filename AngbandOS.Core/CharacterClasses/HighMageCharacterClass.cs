// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.CharacterClasses;

internal class HighMageCharacterClass : CharacterClass
{
    private HighMageCharacterClass(Game savedGame) : base(savedGame) { }
    protected override (int, bool?, string)[]? ExperienceLevelHasHeavyArmorAndEnhancementBindingTuples => new (int, bool?, string)[] { 
        (1, null, nameof(HighMageCharacterClassItemEnhancement)) 
    };
    public override int FriendsUpkeepDivider => 12;
    public override string Title => "High-Mage";
    public override string InvokeSpiritsBeamProbabilityRollExpression => "X+10";
    public override string SpellOfWonderBeamProbabilityRollExpression => "X+10";
    public override string TarotDrawRollExpression => "1d110+X/5";
    public override double ManaFactor => 1.25;
    public override int? SpellMinFailChance => 5;
    public override int MeleeToHit => 34;
    public override int DisarmBonusPerLevel => 7;
    public override int MeleeAttackBonusPerLevel => 15;
    public override int HitDieBonus => 0;
    public override int ExperienceFactor => 30;
    protected override string PrimaryStateAbilityBindingKey => nameof(IntelligenceAbility);
    public override string[] Info => new string[] {
        "INT based spell casters who specialise in a single realm",
        "of magic. They may choose any realm, and are better at",
        "casting spells from that realm than a normal mage. High",
        "mages also get more mana than other spell casters do.",
        "Wearing too much armor disrupts their casting."
    };
    public override int SpellWeight => 300;

    /// <summary>
    /// Returns true, because arcane spell casting movement can be encumbered by the spell weight of the players armor.
    /// </summary>
    public override bool WeightEncumbersMovement => true;


    /// <summary>
    /// Returns true, because arcane spell casting requires the players hands to be unrestricted for spell casting.
    /// </summary>
    public override bool CoveredHandsRestrictCasting => true;


    public override bool DoesNotGainSpellLevelsUntilFirstSpellLevel => true;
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
    public override (int? MinLevel, int AttackCount)[] MaximumMeleeAttacksPerRound => new (int?, int)[]
    {
        (null, 4)
    };
    public override int MaximumWeight => 40;
    public override int AttackSpeedMultiplier => 2;
    protected override (string?, int)[]? ArtifactBiasAndWeightBindingKeys => new (string?, int)[] { (nameof(MageArtifactBias), 1) };
    public override bool SenseInventoryTest(int level) => (0 != Game.RandomLessThan(240000 / (level + 5)));
    protected override string[] AvailablePrimaryRealmBindingKeys => new string[] {
        nameof(LifeRealm),
        nameof(SorceryRealm),
        nameof(NatureRealm),
        nameof(ChaosRealm),
        nameof(DeathRealm),
        nameof(TarotRealm),
        nameof(FolkRealm),
        nameof(CorporealRealm)
    };
}
