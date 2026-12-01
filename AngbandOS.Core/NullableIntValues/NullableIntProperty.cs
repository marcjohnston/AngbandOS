// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Properties;

internal abstract class NullableIntProperty : ChangeTracker, INullableIntValue
{
    private NullableIntProperty(Game game) : base(game) { }

    public int? Value { get; private set; }

    public void SetValue(int? value)
    {
        SetValueWithChangeDetection(Value == value, () => Value = value);
    }

    int? INullableIntValue.GetNullableIntValue => Value;

    public override DictionaryGameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(base.SaveGame(saveGameState),
            (nameof(Value), saveGameState.CreateGameStateBag(Value))
        );
    }

    /// <summary>
    /// Returns a string representation of the property value.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return !Value.HasValue ? "" : Value.Value.ToString();
    }
}