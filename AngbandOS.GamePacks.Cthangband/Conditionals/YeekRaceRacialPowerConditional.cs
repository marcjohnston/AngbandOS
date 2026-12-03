namespace AngbandOS.GamePacks.Cthangband;
public class YeekRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(YeekRaceRacialPowerTest), true, 0)
    };
}