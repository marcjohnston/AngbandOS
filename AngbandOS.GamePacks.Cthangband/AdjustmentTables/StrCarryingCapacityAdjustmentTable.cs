namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the Strength value used to calculate carrying capacity. Each unit represents five pounds of capacity. Excess weight can reduce movement speed.</summary>
public class StrCarryingCapacityAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 5, 5),
        (31, 0, 1, 6, 6),
        (41, 0, 1, 7, 7),
        (51, 0, 1, 8, 8),
        (61, 0, 1, 9, 9),
        (71, 0, 1, 10, 10),
        (81, 0, 1, 11, 11),
        (91, 0, 1, 12, 12),
        (101, 0, 1, 13, 13),
        (111, 0, 1, 14, 14),
        (121, 0, 1, 15, 15),
        (131, 0, 1, 16, 16),
        (141, 0, 1, 17, 17),
        (151, 0, 1, 18, 18),
        (161, 0, 1, 19, 19),
        (171, 0, 1, 20, 20),
        (190, 0, 1, 22, 22),
        (200, 0, 1, 24, 24),
        (210, 0, 1, 26, 26),
        (220, 0, 1, 28, 28),
        (230, 0, 1, 30, 30),
        (240, 0, 1, 31, 31),
        (260, 0, 1, 32, 32),
        (280, 0, 1, 33, 33),
        (300, 0, 1, 34, 34),
        (320, 0, 1, 35, 35),
        (340, 0, 1, 36, 36),
        (360, 0, 1, 37, 37),
        (380, 0, 1, 38, 38),
        (400, 0, 1, 39, 39),
    };
}
