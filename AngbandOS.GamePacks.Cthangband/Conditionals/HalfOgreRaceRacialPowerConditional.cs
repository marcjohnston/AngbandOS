namespace AngbandOS.GamePacks.Cthangband;
public class HalfOgreRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(HalfOgreRaceRacialPowerTest), true, 0)
    };
}