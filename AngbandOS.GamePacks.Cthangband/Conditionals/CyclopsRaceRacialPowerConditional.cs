namespace AngbandOS.GamePacks.Cthangband;
public class CyclopsRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(CyclopsRaceRacialPowerTest), true, 0)
    };
}