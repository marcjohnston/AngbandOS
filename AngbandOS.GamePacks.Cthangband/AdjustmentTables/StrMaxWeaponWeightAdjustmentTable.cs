namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the maximum weapon weight in whole pounds that the character can wield without a heavy weapon penalty. The comparison drops any fractional pound from the weapon weight.</summary>
public class StrMaxWeaponWeightAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 4, 4),
        (31, 0, 1, 5, 5),
        (41, 0, 1, 6, 6),
        (51, 0, 1, 7, 7),
        (61, 0, 1, 8, 8),
        (71, 0, 1, 10, 10),
        (81, 0, 1, 12, 12),
        (91, 0, 1, 14, 14),
        (101, 0, 1, 16, 16),
        (111, 0, 1, 18, 18),
        (121, 0, 1, 20, 20),
        (131, 0, 1, 22, 22),
        (141, 0, 1, 24, 24),
        (151, 0, 1, 26, 26),
        (161, 0, 1, 28, 28),
        (171, 0, 1, 30, 30),
        (200, 0, 1, 35, 35),
        (210, 0, 1, 40, 40),
        (220, 0, 1, 45, 45),
        (230, 0, 1, 50, 50),
        (240, 0, 1, 55, 55),
        (250, 0, 1, 60, 60),
        (260, 0, 1, 65, 65),
        (270, 0, 1, 70, 70),
        (280, 0, 1, 80, 80),
        (330, 0, 1, 90, 90),
        (380, 0, 1, 100, 100),
    };
}
