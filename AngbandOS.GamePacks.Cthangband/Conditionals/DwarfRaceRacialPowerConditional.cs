namespace AngbandOS.GamePacks.Cthangband;
public class DwarfRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(DwarfRaceRacialPowerTest), true, 0)
    };
}