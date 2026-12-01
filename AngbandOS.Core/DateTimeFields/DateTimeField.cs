// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Properties;

internal abstract class DateTimeField : ChangeTracker, IDateAndTimeValue
{
    protected DateTimeField(Game game) : base(game) { }
    protected DateTimeField(Game game, RestoreGameState restoreGameState) : base(game, restoreGameState)
    {
        Value = restoreGameState.GetByKey(nameof(Value)).GetDateTime();
    }

    public override void RestoreGame(RestoreGameState restoreGameState)
    {
        base.RestoreGame(restoreGameState);
        Value = restoreGameState.GetByKey(nameof(Value)).GetDateTime();
    }
    
    public DateTime Value { get; private set; }
    public override DictionaryGameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(base.SaveGame(saveGameState),
            (nameof(Value), new DateTimeValueGameStateBag(Value))
        );
    }

    DateTime IDateAndTimeValue.GetDateAndTimeValue => Value;

    public void SetValue(DateTime value)
    {
        SetValueWithChangeDetection(Value == value, () => Value = value);
    }

    public override string ToString()
    {
        return Value.ToString();
    }
}
