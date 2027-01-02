namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the Strength component used to find the row in the melee attacks per round table. Multiply it by the class attack speed multiplier, divide by the greater of the weapon weight and the class MaximumWeight setting, and cap the row at 11. This value also affects door bashing and throwing distance.</summary>
public class StrAttackSpeedComponentAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 3, 3),
        (31, 0, 1, 4, 4),
        (41, 0, 1, 5, 5),
        (51, 0, 1, 6, 6),
        (61, 0, 1, 7, 7),
        (71, 0, 1, 8, 8),
        (81, 0, 1, 9, 9),
        (91, 0, 1, 10, 10),
        (101, 0, 1, 11, 11),
        (111, 0, 1, 12, 12),
        (121, 0, 1, 13, 13),
        (131, 0, 1, 14, 14),
        (141, 0, 1, 15, 15),
        (151, 0, 1, 16, 16),
        (161, 0, 1, 17, 17),
        (171, 0, 1, 20, 20),
        (190, 0, 1, 30, 30),
        (200, 0, 1, 40, 40),
        (210, 0, 1, 50, 50),
        (220, 0, 1, 60, 60),
        (230, 0, 1, 70, 70),
        (240, 0, 1, 80, 80),
        (250, 0, 1, 90, 90),
        (260, 0, 1, 100, 100),
        (270, 0, 1, 110, 110),
        (280, 0, 1, 120, 120),
        (290, 0, 1, 130, 130),
        (300, 0, 1, 140, 140),
        (310, 0, 1, 150, 150),
        (320, 0, 1, 160, 160),
        (330, 0, 1, 170, 170),
        (340, 0, 1, 180, 180),
        (350, 0, 1, 190, 190),
        (360, 0, 1, 200, 200),
        (370, 0, 1, 210, 210),
        (380, 0, 1, 220, 220),
        (390, 0, 1, 230, 230),
        (400, 0, 1, 240, 240),
    };
}
