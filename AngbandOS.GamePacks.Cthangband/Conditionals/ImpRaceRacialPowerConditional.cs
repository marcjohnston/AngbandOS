namespace AngbandOS.GamePacks.Cthangband;
public class ImpRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(ImpRaceRacialPowerTest), true, 0)
    };
}