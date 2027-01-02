namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the Strength bonus added to the tunneling skill used for digging.</summary>
public class StrDiggingBonusAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 0, 0),
        (41, 0, 1, 1, 1),
        (51, 0, 1, 2, 2),
        (61, 0, 1, 3, 3),
        (71, 0, 1, 4, 4),
        (91, 0, 1, 5, 5),
        (111, 0, 1, 6, 6),
        (131, 0, 1, 7, 7),
        (151, 0, 1, 8, 8),
        (171, 0, 1, 9, 9),
        (190, 0, 1, 10, 10),
        (200, 0, 1, 12, 12),
        (210, 0, 1, 15, 15),
        (220, 0, 1, 20, 20),
        (230, 0, 1, 25, 25),
        (240, 0, 1, 30, 30),
        (250, 0, 1, 35, 35),
        (260, 0, 1, 40, 40),
        (270, 0, 1, 45, 45),
        (280, 0, 1, 50, 50),
        (290, 0, 1, 55, 55),
        (300, 0, 1, 60, 60),
        (310, 0, 1, 65, 65),
        (320, 0, 1, 70, 70),
        (330, 0, 1, 75, 75),
        (340, 0, 1, 80, 80),
        (350, 0, 1, 85, 85),
        (360, 0, 1, 90, 90),
        (370, 0, 1, 95, 95),
        (380, 0, 1, 100, 100),
    };
}
