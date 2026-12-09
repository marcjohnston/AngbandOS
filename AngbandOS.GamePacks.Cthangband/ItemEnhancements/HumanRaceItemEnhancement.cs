namespace AngbandOS.GamePacks.Cthangband;
public class HumanRaceItemEnhancement : ItemEnhancementGameConfiguration
{
    public override (string AttributeName, string Expression)[]? SummationAttributeAndExpressionBindings => new (string AttributeName, string Expression)[]
    {
        (nameof(PerceptionAttribute), "20"),
    };
}
