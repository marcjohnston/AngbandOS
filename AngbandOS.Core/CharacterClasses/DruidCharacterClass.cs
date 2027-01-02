// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.CharacterClasses;

internal class DruidCharacterClass : CharacterClass
{
    private DruidCharacterClass(Game savedGame) : base(savedGame) { }
    protected override (int, bool?, string)[]? ExperienceLevelHasHeavyArmorAndEnhancementBindingTuples => new (int, bool?, string)[] { 
        (1, null, nameof(DruidCharacterClassItemEnhancement)) 
    };
    public override string Title => "Druid";
    public override int UnpriestlyWeaponAdditionalFailureChance => 25;
    public override int? AttackAndDamageBonusForUnpriestlyWeapon => -2;

    public override int? SpellMinFailChance => 5;
    public override int MeleeToHit => 48;
    public override int DisarmBonusPerLevel => 8;
    public override int MeleeAttackBonusPerLevel => 20;
    public override int HitDieBonus => 3;
    public override int ExperienceFactor => 20;
    protected override string PrimaryStateAbilityBindingKey => nameof(WisdomAbility);
    public override string[] Info => new string[] {
        "Nature priests who use WIS based spell casting and who are",
        "limited to the Nature realm. As priests, they can't use",
        "edged weapons unless those weapons are holy; but they can",
        "wear heavy armor without it disrupting their casting."
    };
    public override int SpellWeight => 350;

    public override bool DoesNotGainSpellLevelsUntilFirstSpellLevel => true;

    /// <summary>
    /// Returns "prayer" because the diving casting type uses prayers.
    /// </summary>
    public override string MagicType => "prayer";

    /// <summary>
    /// Returns false, because the diving casting type does not allow the player to choose which prayer to learn.
    /// </summary>
    public override bool CanChooseSpellToStudy => false;

    /// <summary>
    /// Returns "prayer" because the diving casting type uses prayers for magic.
    /// </summary>
    public override string SpellNoun => "prayer";

    /// <summary>
    /// Returns "recite" because the divine casting type recites prayers; as opposed to casting spells.
    /// </summary>
    public override string CastVerb => "recite";

    /// <summary>
    /// Returns true, because the Druid class is divine and spellbooks should render as a simple book.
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
    protected override (string?, int)[]? ArtifactBiasAndWeightBindingKeys => new (string?, int)[] { (nameof(PriestlyArtifactBias), 1) };
    public override bool SenseInventoryTest(int level) => (0 != Game.RandomLessThan(10000 / ((level * level) + 40)));
    protected override string[] AvailablePrimaryRealmBindingKeys => new string[] {
        nameof(NatureRealm)
    };
}
