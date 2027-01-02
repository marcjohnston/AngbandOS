using AngbandOS.Core.Interface.Configuration.Annotations;

namespace AngbandOS.Core.Interface.Configuration;

/// <summary>Defines the input thresholds and possible results of one adjustment table.</summary>
/// <remarks>Each row is data. The runtime table validates and groups the rows during binding.</remarks>
public class AdjustmentTableGameConfiguration : NonCompositeSingletonGameConfiguration
{
    /// <summary>Inclusive value and severity minima select a group. Relative weights select an inclusive result interval.</summary>
    [ConfigurationProperty("(int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[]",
        Title = "Adjustment Weights",
        Description = "Select the highest minimum value reached, then the highest minimum severity reached within that group. Below either first minimum, use the first group. Matching rows use positive relative weights. Both adjustment limits are inclusive. Equal limits give a fixed result.")]
    [ConfigurationTupleItem("MinimumValue", Title = "Minimum Value")]
    [ConfigurationTupleItem("MinimumSeverity", Title = "Minimum Severity")]
    [ConfigurationTupleItem("Weight", Title = "Weight")]
    [ConfigurationTupleItem("MinimumAdjustment", Title = "Minimum Adjustment")]
    [ConfigurationTupleItem("MaximumAdjustment", Title = "Maximum Adjustment")]
    public virtual (int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)[] AdjustmentWeights { get; set; } = System.Array.Empty<(int MinimumValue, int MinimumSeverity, int Weight, int MinimumAdjustment, int MaximumAdjustment)>();
}
