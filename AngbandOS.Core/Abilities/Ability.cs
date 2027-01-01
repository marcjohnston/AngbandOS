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

    public void Bind() { }
    public void RestoreGame(RestoreGameState restoreGameState) 
    {            
        Adjusted = restoreGameState.GetByKey(nameof(Adjusted)).GetInt();
        AdjustedMax = restoreGameState.GetByKey(nameof(AdjustedMax)).GetInt();
        Bonus = restoreGameState.GetByKey(nameof(Bonus)).GetInt();
        Innate = restoreGameState.GetByKey(nameof(Innate)).GetInt();
        InnateMax = restoreGameState.GetByKey(nameof(InnateMax)).GetInt();
        int encoding = restoreGameState.GetByKey(ScoreEncodingKey).GetInt();
        if (encoding >= 0)
        {
            Innate = AbilityScoreRules.FromClassic(Innate);
            InnateMax = AbilityScoreRules.FromClassic(InnateMax);
            Adjusted = RestoreAdjusted(Innate, Adjusted);
            AdjustedMax = RestoreAdjusted(InnateMax, AdjustedMax);
        }
        else if (encoding != LinearTenths)
        {
            throw new InvalidOperationException($"Unknown ability score encoding {encoding}.");
        }

        // Earlier saves could cache an uncapped result. Preserve the contributing values.
        Adjusted = Game.AbilityScores.ClampScore(Adjusted);
        AdjustedMax = Game.AbilityScores.ClampScore(AdjustedMax);
    }

    private int RestoreAdjusted(int innate, int savedClassic)
    {
        // Recover tenths lost to the old threshold rounding when the cache was current.
        int recalculated = Game.AbilityScores.ApplyBonus(innate, Bonus);
        return AbilityScoreRules.ToClassic(recalculated) == savedClassic
            ? recalculated : AbilityScoreRules.FromClassic(savedClassic);
    }

    public void InitializationComplete() { }

    public virtual GameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(
            (nameof(Adjusted), saveGameState.CreateGameStateBag(Adjusted)),
            (nameof(AdjustedMax), saveGameState.CreateGameStateBag(AdjustedMax)),
            (nameof(Bonus), saveGameState.CreateGameStateBag(Bonus)),
            (nameof(Innate), saveGameState.CreateGameStateBag(Innate)),
            (nameof(InnateMax), saveGameState.CreateGameStateBag(InnateMax)),
            (ScoreEncodingKey, saveGameState.CreateGameStateBag(LinearTenths))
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

    // The sixth save slot formerly contained a derived table index (0..37).
    // Keep its name and position for sequential saves. Negative values mark the unit format.
    private const string ScoreEncodingKey = "TableIndex";
    private const int LinearTenths = -1;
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
    public int CharismaPriceAdjustment => Game.AbilityScores.CharismaPriceAdjustment[Adjusted];

    /// <summary>
    /// Con bonus to health (per hit die), stored as double actual bonus
    /// </summary>
    public int ConHealthBonus => Game.AbilityScores.ConHealthBonus[Adjusted];

    /// <summary>
    /// Con bonus to recovery from wounds and poison
    /// </summary>
    public int ConRecoverySpeed => Game.AbilityScores.ConRecoverySpeed[Adjusted];

    /// <summary>
    /// Dex bonus to armor class (stored as bonus)
    /// </summary>
    public int DexArmorClassBonus => Game.AbilityScores.DexArmorClassBonus[Adjusted];

    /// <summary>
    /// Dex bonus for attacks (stored as bonus)
    /// </summary>
    public int DexAttackBonus => Game.AbilityScores.DexAttackBonus[Adjusted];

    /// <summary>
    /// Dex component put towards number of attacks
    /// </summary>
    public int DexAttackSpeedComponent => Game.AbilityScores.DexAttackSpeedComponent[Adjusted];

    /// <summary>
    /// Dex bonus for disarming traps
    /// </summary>
    public int DexDisarmBonus => Game.AbilityScores.DexDisarmBonus[Adjusted];

    /// <summary>
    /// Dex-based chance to avoid theft
    /// </summary>
    public int DexTheftAvoidance => Game.AbilityScores.DexTheftAvoidance[Adjusted];

    /// <summary>
    /// Number of half-spells per level
    /// </summary>
    public int HalfSpellsPerLevel => Game.AbilityScores.HalfSpellsPerLevel[Adjusted];

    /// <summary>
    /// Int bonus to disarm traps
    /// </summary>
    public int IntDisarmBonus => Game.AbilityScores.IntDisarmBonus[Adjusted];

    /// <summary>
    /// Int bonus to using devices
    /// </summary>
    public int IntUseDeviceBonus => Game.AbilityScores.IntUseDeviceBonus[Adjusted];

    /// <summary>
    /// Bonus to mana per level, (stored as double actual bonus)
    /// </summary>
    public int ManaBonus => Game.AbilityScores.ManaBonus[Adjusted];

    /// <summary>
    /// Spell failure reduction
    /// </summary>
    public int SpellFailureReduction => Game.AbilityScores.SpellFailureReduction[Adjusted];

    /// <summary>
    /// Minimum spell failure chance
    /// </summary>
    public int SpellMinFailChance => Game.AbilityScores.SpellMinFailChance[Adjusted];

    /// <summary>
    /// Str bonus for attacks (stored as bonus)
    /// </summary>
    public int StrAttackBonus => Game.AbilityScores.StrAttackBonus[Adjusted];

    /// <summary>
    /// Str component put towards number of attacks
    /// </summary>
    public int StrAttackSpeedComponent => Game.AbilityScores.StrAttackSpeedComponent[Adjusted];

    /// <summary>
    /// Str-based carrying capacity (tenths of lb)
    /// </summary>
    public int StrCarryingCapacity => Game.AbilityScores.StrCarryingCapacity[Adjusted];

    /// <summary>
    /// Str bonus to damage
    /// </summary>
    public int StrDamageBonus => Game.AbilityScores.StrDamageBonus[Adjusted];

    /// <summary>
    /// Str bonus to digging
    /// </summary>
    public int StrDiggingBonus => Game.AbilityScores.StrDiggingBonus[Adjusted];

    /// <summary>
    /// Str-based max weapon weight (tenths of lb)
    /// </summary>
    public int StrMaxWeaponWeight => Game.AbilityScores.StrMaxWeaponWeight[Adjusted];

    /// <summary>
    /// Wis bonus to saving throws
    /// </summary>
    public int WisSavingThrowBonus => Game.AbilityScores.WisSavingThrowBonus[Adjusted];
}
