namespace AngbandOS.GamePacks.Cthangband;
public class MindFlayerRaConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(MindFlayerRaceRacialPowerTest), true, 0)
    };
}