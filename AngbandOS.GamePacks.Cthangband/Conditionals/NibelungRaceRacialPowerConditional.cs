namespace AngbandOS.GamePacks.Cthangband;
public class NibelungRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(NibelungRaceRacialPowerTest), true, 0)
    };
}