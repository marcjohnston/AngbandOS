namespace AngbandOS.GamePacks.Cthangband;
public class HalfTitanRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(HalfTitanRaceRacialPowerTest), true, 0)
    };
}