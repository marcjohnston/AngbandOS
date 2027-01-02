namespace AngbandOS.GamePacks.Cthangband;

/// <summary>Selects the number of half-spells allowed per spellcasting level. Multiply the value by the number of spellcasting levels and divide by two, dropping any fraction.</summary>
public class HalfSpellsPerLevelAdjustmentTable : AdjustmentTableGameConfiguration
{
    /// <inheritdoc/>
    public override (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = new (int, int, int, int, int)[]
    {
        (30, 0, 1, 0, 0),
        (71, 0, 1, 1, 1),
        (111, 0, 1, 2, 2),
        (230, 0, 1, 3, 3),
        (270, 0, 1, 4, 4),
        (300, 0, 1, 5, 5),
        (390, 0, 1, 6, 6),
    };
}
