// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal abstract class IntField : ChangeTracker, IIntValue
{
    protected IntField(Game game) : base(game) { }
    public override void RestoreGame(RestoreGameState restoreGameState)
    {
        base.RestoreGame(restoreGameState);
        Value = restoreGameState.GetByKey(nameof(Value)).GetInt();
    }

    public int Value { get; private set; }

    int IIntValue.GetIntValue => Value;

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
        SetValueWithChangeDetection(Value == value, () => Value = value);
    }

    /// <summary>
    /// Returns a string representation of the property value.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return Value.ToString();
    }
}
