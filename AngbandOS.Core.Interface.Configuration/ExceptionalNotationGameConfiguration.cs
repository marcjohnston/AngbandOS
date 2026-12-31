// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
using AngbandOS.Core.Interface.Configuration.Annotations;

namespace AngbandOS.Core.Interface.Configuration;

public class ExceptionalNotationGameConfiguration : NonCompositeSingletonGameConfiguration
{
    [ConfigurationProperty("int",
        Title = "Threshold",
        Description = "Whole value where exceptional notation begins.")]
    public virtual int Threshold { get; set; } = 0;

    [ConfigurationProperty("string",
        Title = "Separator",
        Description = "Text before the suffix. An empty separator displays rounded whole values.")]
    public virtual string Separator { get; set; } = "";

    [ConfigurationProperty("int",
        Title = "Minimum Suffix Digits",
        Description = "Minimum number of suffix digits, padded with leading zeros.")]
    public virtual int MinimumSuffixDigits { get; set; } = 0;

    [ConfigurationProperty("int",
        Title = "Maximum Suffix",
        Description = "Largest suffix to display before using overflow notation.")]
    public virtual int MaximumSuffix { get; set; } = int.MaxValue;

    [ConfigurationProperty("bool",
        Title = "Show Suffix At Threshold",
        Description = "Display a zero suffix at the threshold.")]
    public virtual bool ShowSuffixAtThreshold { get; set; } = false;

    [ConfigurationProperty("string",
        Title = "Overflow Notation",
        Description = "Text used when the suffix exceeds the maximum.")]
    public virtual string OverflowNotation { get; set; } = "";

    [ConfigurationProperty("int",
        Title = "Scale",
        Description = "Number of stored units per whole point. Must be positive.")]
    public virtual int Scale { get; set; } = 1;
}
