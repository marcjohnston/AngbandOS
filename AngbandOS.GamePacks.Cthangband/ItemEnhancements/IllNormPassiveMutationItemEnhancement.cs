namespace AngbandOS.GamePacks.Cthangband;

/// <summary>
/// Illusion of Normality grants eight points plus two per level, less one per
/// started Charisma point through 18 and one per additional tenth above 18.
/// </summary>
public class IllNormPassiveMutationItemEnhancement : ItemEnhancementGameConfiguration
{
    /// <summary>CHA is adjusted Charisma in tenths. X is the character level.</summary>
    public override (string AttributeName, string Expression)[]? SummationAttributeAndExpressionBindings => new (string AttributeName, string Expression)[]
    {
        (nameof(BonusCharismaAttribute), "8+2*X-CEIL(MIN(CHA,180)/10)-MAX(0,CHA-180)"),
    };
}
