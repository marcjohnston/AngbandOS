namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the Charisma price adjustment as a percentage of normal price.</summary>
public class CharismaPriceAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 130, 130),
        (31, 0, 1, 125, 125),
        (41, 0, 1, 122, 122),
        (51, 0, 1, 120, 120),
        (61, 0, 1, 118, 118),
        (71, 0, 1, 116, 116),
        (81, 0, 1, 114, 114),
        (91, 0, 1, 112, 112),
        (101, 0, 1, 110, 110),
        (111, 0, 1, 108, 108),
        (121, 0, 1, 106, 106),
        (131, 0, 1, 104, 104),
        (141, 0, 1, 103, 103),
        (151, 0, 1, 102, 102),
        (161, 0, 1, 101, 101),
        (171, 0, 1, 100, 100),
        (190, 0, 1, 99, 99),
        (200, 0, 1, 98, 98),
        (210, 0, 1, 97, 97),
        (220, 0, 1, 96, 96),
        (230, 0, 1, 95, 95),
        (240, 0, 1, 94, 94),
        (250, 0, 1, 93, 93),
        (260, 0, 1, 92, 92),
        (270, 0, 1, 91, 91),
        (280, 0, 1, 90, 90),
        (290, 0, 1, 89, 89),
        (300, 0, 1, 88, 88),
        (310, 0, 1, 87, 87),
        (320, 0, 1, 86, 86),
        (330, 0, 1, 85, 85),
        (340, 0, 1, 84, 84),
        (350, 0, 1, 83, 83),
        (360, 0, 1, 82, 82),
        (370, 0, 1, 81, 81),
        (380, 0, 1, 80, 80),
        (390, 0, 1, 79, 79),
        (400, 0, 1, 78, 78),
    };
}
