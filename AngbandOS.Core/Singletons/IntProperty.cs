// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Properties;

internal abstract class IntProperty : Property, IIntValue
{
    protected IntProperty(Game game) : base(game) { }
    public override void RestoreGame(RestoreGameState restoreGameState)
    {
        base.RestoreGame(restoreGameState);
        Value = restoreGameState.GetByKey(nameof(Value)).GetInt();
    }

    public int Value { get; private set; }

    public int IntValue => Value;

    public override DictionaryGameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(base.SaveGame(saveGameState),
            (nameof(Value), new IntValueGameStateBag(Value))
        );
    }

    public void AddValue(int value)
    {
        SetValue(Value + value);
    }

    public void SetValue(int value)
    {
        // TODO: Currently there is no detection that the value is actually changing.  This allows us to use the Gold = Gold to set the flag for FlaggedActions compatability
        // Allow derived classes to perform additional after set functionality.
        OnBeforeSet();

        Value = value;

        // Call the set method for the base Property class.
        SetChangedFlag();

        // Allow derived classes to perform additional after set functionality.
        OnAfterSet();
    }

    protected virtual void OnBeforeSet() { }
    protected virtual void OnAfterSet() { }

    /// <summary>
    /// Returns a string representation of the property value.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return Value.ToString();
    }
}
