// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal abstract class StringValue : ChangeTracker, IStringValue
{
    protected StringValue(Game game) : base(game) { }

    public override void RestoreGame(RestoreGameState restoreGameState)
    {
        base.RestoreGame(restoreGameState);
        Value = restoreGameState.GetByKey(nameof(Value)).GetString();
    }
    public string Value { get; private set; }
    public override DictionaryGameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(base.SaveGame(saveGameState),
            (nameof(Value), new StringValueGameStateBag(Value))
        );
    }

    string IStringValue.GetStringValue => Value;

    public void SetValue(string value)
    {
        SetValueWithChangeDetection(Value == value, () => Value = value);
    }

    public override string ToString()
    {
        return Value;
    }
}
