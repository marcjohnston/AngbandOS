// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.CharacterClasses;

internal class ChannelerCharacterClass : CharacterClass
{
    private ChannelerCharacterClass(Game savedGame) : base(savedGame) { }
    protected override (int, bool?, string)[]? ExperienceLevelHasHeavyArmorAndEnhancementBindingTuples => new (int, bool?, string)[] { 
        (1, null, nameof(ChannelerCharacterClassItemEnhancement)) 
    };
    public override string Title => "Channeler";
    public override bool RenderMinFail => false;
    public override bool RenderSpellsPerLevel => false;
    public override int MeleeToHit => 40;
    public override int DisarmBonusPerLevel => 12;
    public override int MeleeAttackBonusPerLevel => 15;
    public override int HitDieBonus => 1;
    public override int ExperienceFactor => 30;
    protected override string PrimaryStateAbilityBindingKey => nameof(CharismaAbility);
    public override string[] Info => new string[] {
        "Similar to a spell caster, but rather than casting spells",
        "from a book, they can use their CHA to channel mana into",
        "most types of item, powering the effects of the items",
        "without depleting them."
    };
    public override int SpellWeight => 400;

    /// <summary>
    /// Returns true, because channeling casting allows the player to use mana instead of consuming the item.
    /// </summary>
    public override bool CanUseManaInsteadOfConsumingItem => true;
    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) HalfSpellsPerLevelAbilityAndAdjustmentTableBindingKeys =>
        (nameof(CharismaAbility), nameof(HalfSpellsPerLevelAdjustmentTable));

    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) ManaAbilityAndAdjustmentTableBindingKeys =>
        (nameof(CharismaAbility), nameof(ManaBonusAdjustmentTable));

    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) SpellFailureReductionAbilityAndAdjustmentTableBindingKeys =>
        (nameof(CharismaAbility), nameof(SpellFailureReductionAdjustmentTable));

    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) MinimumSpellFailureAbilityAndAdjustmentTableBindingKeys =>
        (nameof(CharismaAbility), nameof(SpellMinFailChanceAdjustmentTable));
    public override (int? MinLevel, int AttackCount)[] MaximumMeleeAttacksPerRound => new (int?, int)[]
    {
        (null, 4)
    };
    public override int MaximumWeight => 40;
    public override int AttackSpeedMultiplier => 2;
    protected override (string?, int)[]? ArtifactBiasAndWeightBindingKeys => new (string?, int)[] { (nameof(MageArtifactBias), 1) };
    public override bool SenseInventoryTest(int level) => (0 != Game.RandomLessThan(9000 / ((level * level) + 40)));
    public override bool DetailedSenseInventory => true;
}
