namespace AngbandOS.GamePacks.Cthangband;
public class GreatOneRaceDreamingPowerRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(GreatOneRaceDreamingPowerRacialPowerTest), true, 0)
    };
}