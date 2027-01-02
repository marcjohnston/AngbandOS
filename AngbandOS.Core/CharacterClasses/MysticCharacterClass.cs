// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.CharacterClasses;

internal class MysticCharacterClass : CharacterClass
{
    private MysticCharacterClass(Game savedGame) : base(savedGame) { }
    protected override (int, bool?, string)[]? ExperienceLevelHasHeavyArmorAndEnhancementBindingTuples => new (int, bool?, string)[]
    {
        (1, null, nameof(MysticCharacterClassItemEnhancement)),
        (10, null, nameof(MysticCharacterClassLevel10ItemEnhancement)),
        (25, null, nameof(MysticCharacterClassLevel25ItemEnhancement)),
        (30, false, nameof(MysticCharacterClassLevel30ItemEnhancement)),
        (40, null, nameof(MysticCharacterClassLevel40ItemEnhancement)),
    };
    public override bool IsMartialArtist => true;
    public override string Title => "Mystic";
    public override bool RenderSpellsPerLevel => false;
    public override int MeleeToHit => 64;
    public override int DisarmBonusPerLevel => 14;
    public override int MeleeAttackBonusPerLevel => 40;
    public override int HitDieBonus => 6;
    public override int ExperienceFactor => 40;
    protected override string PrimaryStateAbilityBindingKey => nameof(WisdomAbility);
    public override string[] Info => new string[] {
        "Mystics master both martial and psionic arts, which they",
        "power using WIS. Can resist confusion (at lvl 10), fear",
        "(lvl 25), paralysis (lvl 30). Telepathy (lvl 40). While",
        "wearing only light armor they can move faster and dodge,",
        "and while not wielding a weapon they do increased damage."
    };
    public override string MagicType => "psychic talents";
    public override int SpellWeight => 300;
    public override void Cast() => CastMentalism();
    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) HalfSpellsPerLevelAbilityAndAdjustmentTableBindingKeys =>
        (nameof(WisdomAbility), nameof(HalfSpellsPerLevelAdjustmentTable));

    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) ManaAbilityAndAdjustmentTableBindingKeys =>
        (nameof(WisdomAbility), nameof(ManaBonusAdjustmentTable));

    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) SpellFailureReductionAbilityAndAdjustmentTableBindingKeys =>
        (nameof(WisdomAbility), nameof(SpellFailureReductionAdjustmentTable));

    /// <inheritdoc/>
    protected override (string AbilityNameBindingKey, string AdjustmentTableBindingKey) MinimumSpellFailureAbilityAndAdjustmentTableBindingKeys =>
        (nameof(WisdomAbility), nameof(SpellMinFailChanceAdjustmentTable));
    public override (int? MinLevel, int AttackCount)[] MaximumMeleeAttacksPerRound => new (int?, int)[]
    {
        (null, 3),
        (40, 4)
    };
    public override int MaximumWeight => 40;
    public override int AttackSpeedMultiplier => 4;
    protected override (string?, int)[]? ArtifactBiasAndWeightBindingKeys => new (string?, int)[] { (nameof(PriestlyArtifactBias), 1) };
    public override bool SenseInventoryTest(int level) => (0 != Game.RandomLessThan(55000 / ((level * level) + 40)));

    /// <summary>
    /// Returns a weight limit, because characters of this class study martial arts.
    /// </summary>
    protected override string? ArmorMaxWeightExpressionText => "100+4*X";
}
