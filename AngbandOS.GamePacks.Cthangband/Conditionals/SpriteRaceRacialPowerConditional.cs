namespace AngbandOS.GamePacks.Cthangband;
public class SpriteRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(SpriteRaceRacialPowerTest), true, 0)
    };
}