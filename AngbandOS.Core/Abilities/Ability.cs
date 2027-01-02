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

    public WeightedAdjustment IncreaseWeightedAdjustment { get; private set; } = null!;
    public WeightedAdjustment DecreaseWeightedAdjustment { get; private set; } = null!;

    internal string IncreaseBindingKey { get; set; } = null!;
    internal string DecreaseBindingKey { get; set; } = null!;

    public void Bind()
    {
        IncreaseWeightedAdjustment = Game.SingletonRepository.Get<WeightedAdjustment>(IncreaseBindingKey);
        DecreaseWeightedAdjustment = Game.SingletonRepository.Get<WeightedAdjustment>(DecreaseBindingKey);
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

    /// <summary>
    /// Price adjustment for charisma (as a percentage of normal price)
    /// </summary>
    public int CharismaPriceAdjustment => Game.CharismaPriceAdjustment.GetAdjustment(Adjusted);

    /// <summary>
    /// Con bonus to health (per hit die), stored as double actual bonus
    /// </summary>
    public int ConHealthBonus => Game.ConHealthBonus.GetAdjustment(Adjusted);

    /// <summary>
    /// Con bonus to recovery from wounds and poison
    /// </summary>
    public int ConRecoverySpeed => Game.ConRecoverySpeed.GetAdjustment(Adjusted);

    /// <summary>
    /// Dex bonus to armor class (stored as bonus)
    /// </summary>
    public int DexArmorClassBonus => Game.DexArmorClassBonus.GetAdjustment(Adjusted);

    /// <summary>
    /// Dex bonus for attacks (stored as bonus)
    /// </summary>
    public int DexAttackBonus => Game.DexAttackBonus.GetAdjustment(Adjusted);

    /// <summary>
    /// Dex component put towards number of attacks
    /// </summary>
    public int DexAttackSpeedComponent => Game.DexAttackSpeedComponent.GetAdjustment(Adjusted);

    /// <summary>
    /// Dex bonus for disarming traps
    /// </summary>
    public int DexDisarmBonus => Game.DexDisarmBonus.GetAdjustment(Adjusted);

    /// <summary>
    /// Dex-based chance to avoid theft
    /// </summary>
    public int DexTheftAvoidance => Game.DexTheftAvoidance.GetAdjustment(Adjusted);

    /// <summary>
    /// Number of half-spells per level
    /// </summary>
    public int HalfSpellsPerLevel => Game.HalfSpellsPerLevel.GetAdjustment(Adjusted);

    /// <summary>
    /// Int bonus to disarm traps
    /// </summary>
    public int IntDisarmBonus => Game.IntDisarmBonus.GetAdjustment(Adjusted);

    /// <summary>
    /// Int bonus to using devices
    /// </summary>
    public int IntUseDeviceBonus => Game.IntUseDeviceBonus.GetAdjustment(Adjusted);

    /// <summary>
    /// Bonus to mana per level, (stored as double actual bonus)
    /// </summary>
    public int ManaBonus => Game.ManaBonus.GetAdjustment(Adjusted);

    /// <summary>
    /// Spell failure reduction
    /// </summary>
    public int SpellFailureReduction => Game.SpellFailureReduction.GetAdjustment(Adjusted);

    /// <summary>
    /// Minimum spell failure chance
    /// </summary>
    public int SpellMinFailChance => Game.SpellMinFailChance.GetAdjustment(Adjusted);

    /// <summary>
    /// Str bonus for attacks (stored as bonus)
    /// </summary>
    public int StrAttackBonus => Game.StrAttackBonus.GetAdjustment(Adjusted);

    /// <summary>
    /// Str component put towards number of attacks
    /// </summary>
    public int StrAttackSpeedComponent => Game.StrAttackSpeedComponent.GetAdjustment(Adjusted);

    /// <summary>
    /// Str-based carrying capacity (tenths of lb)
    /// </summary>
    public int StrCarryingCapacity => Game.StrCarryingCapacity.GetAdjustment(Adjusted);

    /// <summary>
    /// Str bonus to damage
    /// </summary>
    public int StrDamageBonus => Game.StrDamageBonus.GetAdjustment(Adjusted);

    /// <summary>
    /// Str bonus to digging
    /// </summary>
    public int StrDiggingBonus => Game.StrDiggingBonus.GetAdjustment(Adjusted);

    /// <summary>
    /// Str-based max weapon weight (tenths of lb)
    /// </summary>
    public int StrMaxWeaponWeight => Game.StrMaxWeaponWeight.GetAdjustment(Adjusted);

    /// <summary>
    /// Wis bonus to saving throws
    /// </summary>
    public int WisSavingThrowBonus => Game.WisSavingThrowBonus.GetAdjustment(Adjusted);
}
