namespace AngbandOS.GamePacks.Cthangband;
public class HalfTrollRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(HalfTrollRaceRacialPowerTest), true, 0)
    };
}