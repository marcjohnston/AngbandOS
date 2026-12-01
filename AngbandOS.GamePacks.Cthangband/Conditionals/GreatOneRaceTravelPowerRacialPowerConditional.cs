namespace AngbandOS.GamePacks.Cthangband;
public class GreatOneRaceTravelPowerRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(GreatOneRaceTravelPowerRacialPowerTest), true, 0)
    };
}