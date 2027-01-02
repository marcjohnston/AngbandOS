// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

/// <summary>
/// An ability score
/// </summary>
internal abstract class Ability : IGetKey, ISaveGameState
{
    protected Game Game { get; }
    protected Ability(Game game)
    {
        Game = game;
    }

    /// <summary>Selects a signed gain from the current innate score.</summary>
    public AdjustmentTable IncreaseAdjustmentTable { get; private set; } = null!;
    /// <summary>Selects a signed drain from the current innate score and drain severity.</summary>
    public AdjustmentTable DecreaseAdjustmentTable { get; private set; } = null!;

    /// <summary>Gamepack key for this ability’s increase table.</summary>
    public abstract string IncreaseAdjustmentTableBindingKey { get; }
    /// <summary>Gamepack key for this ability’s decrease table.</summary>
    public abstract string DecreaseAdjustmentTableBindingKey { get; }

    /// <summary>Resolves the increase and decrease tables selected by the concrete ability during binding.</summary>
    public void Bind()
    {
        IncreaseAdjustmentTable = Game.SingletonRepository.Get<AdjustmentTable>(IncreaseAdjustmentTableBindingKey);
        DecreaseAdjustmentTable = Game.SingletonRepository.Get<AdjustmentTable>(DecreaseAdjustmentTableBindingKey);
    }

    public void RestoreGame(RestoreGameState restoreGameState) 
    {            
        Adjusted = restoreGameState.GetByKey(nameof(Adjusted)).GetInt();
        AdjustedMax = restoreGameState.GetByKey(nameof(AdjustedMax)).GetInt();
        Bonus = restoreGameState.GetByKey(nameof(Bonus)).GetInt();
        Innate = restoreGameState.GetByKey(nameof(Innate)).GetInt();
        InnateMax = restoreGameState.GetByKey(nameof(InnateMax)).GetInt();
    }

    public void InitializationComplete() { }

    public virtual GameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(
            (nameof(Adjusted), saveGameState.CreateGameStateBag(Adjusted)),
            (nameof(AdjustedMax), saveGameState.CreateGameStateBag(AdjustedMax)),
            (nameof(Bonus), saveGameState.CreateGameStateBag(Bonus)),
            (nameof(Innate), saveGameState.CreateGameStateBag(Innate)),
            (nameof(InnateMax), saveGameState.CreateGameStateBag(InnateMax))
        );
    }

    #region Game State
    /// <summary>
    /// Current effective score in linear tenths
    /// </summary>
    public int Adjusted;

    /// <summary>
    /// Undrained effective score in linear tenths
    /// </summary>
    public int AdjustedMax;

    /// <summary>
    /// Aggregate bonus in gamepack units (whole points)
    /// </summary>
    public int Bonus;

    /// <summary>
    /// Current innate score in linear tenths, before bonuses.
    /// </summary>
    public int Innate;

    /// <summary>
    /// Undrained innate score in linear tenths
    /// </summary>
    public int InnateMax;
    #endregion

    public virtual string Key => GetType().Name;
    public string GetKey => Key;

    /// <summary>
    /// Schedule dependent recalculations after the effective score changes.
    /// </summary>
    public virtual void FlagActions() { }


    public abstract bool HasSustain { get; }
    public abstract string DescStatNeg { get; }
    public abstract string DescStatPos { get; }
    public abstract string Act { get; }
    public abstract string Abbreviation { get; }
    public string Name => $"{Abbreviation}: ";
    public abstract (string bonus1, string bonus2, string bonus3, string bonus4, string bonus5) GetBonuses();

    /// <summary>Selects the Charisma price adjustment as a percentage of normal price.</summary>
    public int CharismaPriceAdjustment => Game.CharismaPriceAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Constitution adjustment to maximum hit points, in half hit points per character level. Multiply the value by the level and divide by two, rounding toward zero.</summary>
    public int ConHealthBonus => Game.ConHealthBonusAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Constitution bonus to recovery from poisoning, stunning and bleeding. Each recovery tick removes one plus this value from each affected timer. Mortal wounds do not heal this way.</summary>
    public int ConRecoverySpeed => Game.ConRecoverySpeedAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Dexterity bonus or penalty added directly to armor class.</summary>
    public int DexArmorClassBonus => Game.DexArmorClassBonusAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Dexterity bonus or penalty to hit. It combines with the Strength bonus to hit.</summary>
    public int DexAttackBonus => Game.DexAttackBonusAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Dexterity column in the melee attacks per round table. Values above 11 use column 11.</summary>
    public int DexAttackSpeedComponent => Game.DexAttackSpeedComponentAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Dexterity bonus added to the trap disarming skill alongside the Intelligence bonus.</summary>
    public int DexDisarmBonus => Game.DexDisarmBonusAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Dexterity contribution to the chance of preventing theft, in percentage points. Add the character level to get the chance unless paralyzed.</summary>
    public int DexTheftAvoidance => Game.DexTheftAvoidanceAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the number of half-spells allowed per spellcasting level. Multiply the value by the number of spellcasting levels and divide by two, dropping any fraction.</summary>
    public int HalfSpellsPerLevel => Game.HalfSpellsPerLevelAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Intelligence bonus added to the trap disarming skill alongside the Dexterity bonus.</summary>
    public int IntDisarmBonus => Game.IntDisarmBonusAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Intelligence bonus added to the skill used to activate magic devices.</summary>
    public int IntUseDeviceBonus => Game.IntUseDeviceBonusAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the mana allowance in half mana points per spellcasting level. Multiply the value by the number of spellcasting levels and divide by two, dropping any fraction.</summary>
    public int ManaBonus => Game.ManaBonusAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the factor used to reduce spell failure. A value of 1 leaves the chance unchanged. Each point above 1 lowers it by 3 percentage points, and 0 raises it by 3.</summary>
    public int SpellFailureReduction => Game.SpellFailureReductionAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the minimum spell failure chance as a percentage. A higher minimum set by the character class takes precedence.</summary>
    public int SpellMinFailChance => Game.SpellMinFailChanceAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Strength bonus or penalty to hit. It combines with the Dexterity bonus to hit.</summary>
    public int StrAttackBonus => Game.StrAttackBonusAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Strength component used to find the row in the melee attacks per round table. Multiply it by the class attack speed multiplier, divide by the greater of the weapon weight and the class MaximumWeight setting, and cap the row at 11. This value also affects door bashing and throwing distance.</summary>
    public int StrAttackSpeedComponent => Game.StrAttackSpeedComponentAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Strength value used to calculate carrying capacity. Each unit represents five pounds of capacity. Excess weight can reduce movement speed.</summary>
    public int StrCarryingCapacity => Game.StrCarryingCapacityAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Strength bonus or penalty to attack damage, in points.</summary>
    public int StrDamageBonus => Game.StrDamageBonusAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Strength bonus added to the tunneling skill used for digging.</summary>
    public int StrDiggingBonus => Game.StrDiggingBonusAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the maximum weapon weight in whole pounds that the character can wield without a heavy weapon penalty. The comparison drops any fractional pound from the weapon weight.</summary>
    public int StrMaxWeaponWeight => Game.StrMaxWeaponWeightAdjustmentTable.GetAdjustment(Adjusted);

    /// <summary>Selects the Wisdom bonus added to the saving throw skill used to resist hostile effects.</summary>
    public int WisSavingThrowBonus => Game.WisSavingThrowBonusAdjustmentTable.GetAdjustment(Adjusted);
}
