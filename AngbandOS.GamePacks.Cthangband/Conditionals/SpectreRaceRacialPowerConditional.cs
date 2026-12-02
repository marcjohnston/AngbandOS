namespace AngbandOS.GamePacks.Cthangband;
public class SpectreRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(SpectreRaceRacialPowerTest), true, 0)
    };
}