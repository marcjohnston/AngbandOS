namespace AngbandOS.GamePacks.Cthangband;
public class HalfOrcRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(HalfOrcRaceRacialPowerTest), true, 0)
    };
}