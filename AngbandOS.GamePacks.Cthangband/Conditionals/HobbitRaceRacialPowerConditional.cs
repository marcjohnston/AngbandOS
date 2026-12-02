namespace AngbandOS.GamePacks.Cthangband;
public class HobbitRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(HobbitRaceRacialPowerTest), true, 0)
    };
}