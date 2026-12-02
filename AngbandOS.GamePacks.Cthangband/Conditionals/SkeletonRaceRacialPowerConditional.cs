namespace AngbandOS.GamePacks.Cthangband;
public class SkeletonRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(SkeletonRaceRacialPowerTest), true, 0)
    };
}