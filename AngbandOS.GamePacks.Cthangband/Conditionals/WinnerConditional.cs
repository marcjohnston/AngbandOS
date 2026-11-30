namespace AngbandOS.GamePacks.Cthangband;
public class WinnerConditional : ConditionalGameConfiguration
{
    public override (string, bool, int)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(BoolValuesEnum.IsWinnerBoolValue), true, 0),
    };
}