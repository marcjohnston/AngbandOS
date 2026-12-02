// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Properties;

/// <summary>
/// Represents a boolean game property.  These properties can be referenced by widgets and conditionals.
/// </summary>
internal abstract class BoolField : ChangeTracker, IBoolValue
{
    protected BoolField(Game game) : base(game) { }
    public override void RestoreGame(RestoreGameState restoreGameState) 
    { 
        base.RestoreGame(restoreGameState);
        Value = restoreGameState.GetByKey(nameof(Value)).GetBool();
    }

    public bool Value { get; private set; }

    /// <summary>
    /// Returns the boolean result of the function.  This method provides the implementation for the IConditional interface.
    /// </summary>
    bool IBoolValue.GetBoolValue => Value;

    public void SetValue(bool value)
    {
        SetValueWithChangeDetection(Value == value, () => Value = value);
    }

    public override string ToString()
    {
        return Value.ToString();
    }

    public override DictionaryGameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(base.SaveGame(saveGameState),
            (nameof(Value), saveGameState.CreateGameStateBag(Value))
        );
    }
}
