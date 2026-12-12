namespace AngbandOS.Core.Interface.Configuration;

public class SummationAttributeGameConfiguration : NonCompositeSingletonGameConfiguration
{
    /// <summary>
    /// Returns true when this attribute is included in the known equipment attribute set even if its item is unknown.
    /// </summary>
    public virtual bool IncludeWhenItemUnknown { get; set; } = true;
}
