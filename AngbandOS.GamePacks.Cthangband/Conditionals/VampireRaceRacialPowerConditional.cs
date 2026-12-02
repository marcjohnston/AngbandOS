namespace AngbandOS.GamePacks.Cthangband;
public class VampireRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(VampireRaceRacialPowerTest), true, 0)
    };
}