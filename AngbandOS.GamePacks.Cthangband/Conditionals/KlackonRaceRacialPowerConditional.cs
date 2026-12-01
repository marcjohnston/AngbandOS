namespace AngbandOS.GamePacks.Cthangband;
public class KlackonRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(KlackonRaceRacialPowerTest), true, 0)
    };
}