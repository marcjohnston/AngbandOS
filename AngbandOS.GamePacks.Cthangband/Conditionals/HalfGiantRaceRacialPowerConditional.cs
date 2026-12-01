namespace AngbandOS.GamePacks.Cthangband;
public class HalfGiantRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(HalfGiantRaceRacialPowerTest), true, 0)
    };
}