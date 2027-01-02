namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the minimum spell failure chance as a percentage. A higher minimum set by the character class takes precedence.</summary>
public class SpellMinFailChanceAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 99, 99),
        (71, 0, 1, 50, 50),
        (81, 0, 1, 30, 30),
        (91, 0, 1, 20, 20),
        (101, 0, 1, 15, 15),
        (111, 0, 1, 12, 12),
        (121, 0, 1, 11, 11),
        (131, 0, 1, 10, 10),
        (141, 0, 1, 9, 9),
        (151, 0, 1, 8, 8),
        (161, 0, 1, 7, 7),
        (171, 0, 1, 6, 6),
        (200, 0, 1, 5, 5),
        (230, 0, 1, 4, 4),
        (270, 0, 1, 3, 3),
        (290, 0, 1, 2, 2),
        (330, 0, 1, 1, 1),
        (380, 0, 1, 0, 0),
    };
}
