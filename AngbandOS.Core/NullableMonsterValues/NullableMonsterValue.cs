// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Properties;

/// <summary>
/// Represents a property that includes change tracking for a nullable monster.
/// </summary>
internal abstract class NullableMonsterValue : ChangeTracker, INullableMonsterValue
{
    protected NullableMonsterValue(Game game) : base(game) { }

    public Monster? Value { get; private set; }

    Monster? INullableMonsterValue.GetNullableMonsterValue => Value;

    public void SetValue(Monster? value)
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

    public override DictionaryGameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(base.SaveGame(saveGameState),
            (nameof(Value), saveGameState.CreateDerivedGameStateBag(Value, typeof(Monster)))
        );
    }

    public override void RestoreGame(RestoreGameState restoreGameState)
    {
        base.RestoreGame(restoreGameState);
        Value = restoreGameState.GetByKey(nameof(Value)).GetDerivedReferenceOrDefault<Monster>(_restoreGameState => new Monster(Game, _restoreGameState));
    }
    protected virtual void OnBeforeSet() { }
    protected virtual void OnAfterSet() { }


    /// <summary>
    /// Returns a string representation of the property value.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return Value == null ? "" : Value.Race.FriendlyName;
    }
}
