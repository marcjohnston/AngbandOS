namespace AngbandOS.GamePacks.Cthangband;

public class ExperienceLevelConditional : ConditionalGameConfiguration
{
    public override (string conditionalName, bool valueConditionalMustBe, int termIndex)[] EnabledNames => new (string, bool, int)[]
    {
        (nameof(BoolValuesEnum.ExperienceLevelsLostBoolFunction), true, 0)
    };
}
