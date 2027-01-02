namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the factor used to reduce spell failure. A value of 1 leaves the chance unchanged. Each point above 1 lowers it by 3 percentage points, and 0 raises it by 3.</summary>
public class SpellFailureReductionAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 0, 0),
        (71, 0, 1, 1, 1),
        (141, 0, 1, 2, 2),
        (171, 0, 1, 3, 3),
        (230, 0, 1, 4, 4),
        (250, 0, 1, 5, 5),
        (260, 0, 1, 6, 6),
        (270, 0, 1, 7, 7),
        (280, 0, 1, 8, 8),
        (290, 0, 1, 9, 9),
        (300, 0, 1, 10, 10),
        (310, 0, 1, 11, 11),
        (320, 0, 1, 12, 12),
        (330, 0, 1, 13, 13),
        (340, 0, 1, 14, 14),
        (350, 0, 1, 15, 15),
        (360, 0, 1, 16, 16),
        (370, 0, 1, 17, 17),
        (380, 0, 1, 18, 18),
        (390, 0, 1, 19, 19),
        (400, 0, 1, 20, 20),
    };
}
