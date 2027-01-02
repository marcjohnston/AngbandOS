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
    public void FlagActions()
    {
        if (Game.HealthAbilityAndAdjustmentTable.Ability == this)
            Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateHealthFlaggedAction)).Set();
        if (Game.CharacterClass.ManaAbilityAndAdjustmentTable.Ability == this)
            Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateManaFlaggedAction)).Set();
        if (Game.CharacterClass.HalfSpellsPerLevelAbilityAndAdjustmentTable.Ability == this)
            Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateSpellsFlaggedAction)).Set();
    }

    /// <summary>Looks up a feature's result using the current effective score, including bonuses.</summary>
    /// <param name="adjustmentTable">The table selected by the game or character class for this feature.</param>
    /// <returns>The result in the feature's own units.</returns>
    public int GetAdjustment(AdjustmentTable adjustmentTable) => adjustmentTable.GetAdjustment(Adjusted);

    public abstract bool HasSustain { get; }
    public abstract string DescStatNeg { get; }
    public abstract string DescStatPos { get; }
    public abstract string Act { get; }
    public abstract string Abbreviation { get; }
    public string Name => $"{Abbreviation}: ";
}
