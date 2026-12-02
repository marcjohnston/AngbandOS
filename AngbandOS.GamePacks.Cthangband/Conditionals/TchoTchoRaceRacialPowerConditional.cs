namespace AngbandOS.GamePacks.Cthangband;
public class TchoTchoRaceRacialPowerConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(TchoTchoRaceRacialPowerTest), true, 0)
    };
}