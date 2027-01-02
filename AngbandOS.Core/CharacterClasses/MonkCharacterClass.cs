// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.CharacterClasses;

internal class MonkCharacterClass : CharacterClass
{
    private MonkCharacterClass(Game savedGame) : base(savedGame) { }
    protected override (int, bool?, string)[]? ExperienceLevelHasHeavyArmorAndEnhancementBindingTuples => new (int, bool?, string)[]
    {
        (1, null, nameof(MonkCharacterClassItemEnhancement)),
        (10, false, nameof(MonkCharacterClassLevel10ItemEnhancement)),
        (25, false, nameof(MonkCharacterClassLevel25ItemEnhancement))
    };
    public override string Title => "Monk";
    public override int MeleeToHit => 64;
    public override int DisarmBonusPerLevel => 15;
    public override int MeleeAttackBonusPerLevel => 40;
    public override int HitDieBonus => 6;
    public override int ExperienceFactor => 40;

    /// <summary>
    /// Returns a weight limit, because characters of this class study martial arts.
    /// </summary>
    protected override string? ArmorMaxWeightExpressionText => "100+4*X";

    protected override string PrimaryStateAbilityBindingKey => nameof(DexterityAbility);
    public override string[] Info => new string[] {
        "Masters of unarmed combat. While wearing only light armor",
        "they can move faster and dodge blows and can learn to",
        "resist paralysis (at lvl 25). While not wielding a weapon",
        "they have extra attacks and do increased damage. They are",
        "WIS based casters using Chaos, Tarot or Corporeal magic."
    };
    public override int SpellWeight => 300;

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
    /// Returns true, because the Monk class is divine and spellbooks should render as a simple book.
    /// </summary>
    public override bool UseAlternateItemNames => true;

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
    public override bool SenseInventoryTest(int level) => (0 != Game.RandomLessThan(20000 / ((level * level) + 40)));
    protected override string[] AvailablePrimaryRealmBindingKeys => new string[] {
        nameof(ChaosRealm),
        nameof(TarotRealm),
        nameof(CorporealRealm)
    };
    public override bool IsMartialArtist => true;
}
