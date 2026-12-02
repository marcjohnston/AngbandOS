namespace AngbandOS.GamePacks.Cthangband;
public class HalfOgreRaceWarriorCharacterClassRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(HalfOgreRaceWarriorCharacterClassRacialPowerTest), true, 0)
    };
}