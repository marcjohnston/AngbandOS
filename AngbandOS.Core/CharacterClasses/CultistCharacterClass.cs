// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
using AngbandOS.GamePacks.Cthangband;

namespace AngbandOS.Core.CharacterClasses;

internal class CultistCharacterClass : CharacterClass
{
    private CultistCharacterClass(Game savedGame) : base(savedGame) { }
    protected override (int, bool?, string)[]? ExperienceLevelHasHeavyArmorAndEnhancementBindingTuples => new (int, bool?, string)[]
    {
        (1, null, nameof(CultistCharacterClassItemEnhancement)),
        (20, null, nameof(CultistCharacterClassLevel20ItemEnhancement))
    };

    public override string Title => "Cultist";
    public override bool RenderChaosMessageForWieldingUnpriestlyWeapon => true;
    public override int UnpriestlyWeaponAdditionalFailureChance => 25;
    public override bool HasPatron => true;
    public override int? SpellMinFailChance => 5;
    public override int MeleeToHit => 30;
    public override int DisarmBonusPerLevel => 7;
    public override int MeleeAttackBonusPerLevel => 15;
    public override int HitDieBonus => 0;
    public override int ExperienceFactor => 30;
    protected override string PrimaryStateAbilityBindingKey => nameof(IntelligenceAbility);
    public override string[] Info => new string[] {
        "INT based spell casters, who use Chaos and another realm",
        "of their choice. Can't wield weapons except for powerful",
        "chaos blades. Learn to resist chaos (at lvl 20). Have a",
        "cult patron who will randomly give them rewards or",
        "punishments as they increase in level."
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
        nameof(ChaosRealm)
    };
    protected override string[] AvailableSecondaryRealmBindingKeys => new string[] {
        nameof(LifeRealm),
        nameof(SorceryRealm),
        nameof(NatureRealm),
        nameof(DeathRealm),
        nameof(TarotRealm),
        nameof(FolkRealm),
        nameof(CorporealRealm)
    };
    public override bool WorshipsADeity => true;

    public override Bonuses? GetBonusesForMeleeWeapon(Item? oPtr)
    {
        // Cultists that are NOT wielding the a blade of chaos lose bonuses for being an unpriestly weapon.
        if (oPtr != null)
        {
            if (!oPtr.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(ChaoticAttribute)).Get())
            {
                return new Bonuses()
                {
                    AttackBonus = -10,
                    DamageBonus = -10,
                    DisplayedAttackBonus = -10,
                    DisplayedDamageBonus = -10,
                    HasUnpriestlyWeapon = true,
                };
            }
        }
        return null;
    }
}
