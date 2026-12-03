// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
using AngbandOS.Core.Interface.Configuration.Annotations;

namespace AngbandOS.Core.Interface.Configuration;

/// <summary>
/// Defines the configuration for apply sustenance to the race from the act of eating and the messages displayed during consumption.
/// </summary>
public class SustenanceScriptGameConfiguration : NonCompositeSingletonGameConfiguration
{
    /// <summary>
    /// Specifies the percentage of the food's nutritional value provided when consumed.
    /// </summary>
    [ConfigurationProperty("int", Title = "Nutritional Value Percentage", Description = "Specifies the percentage of the food's nutritional value that is provided when consumed.", DefaultValue = new string?[] { "100" })]
    public virtual int NutritionalValuePercentage { get; set; } = 100;

    /// <summary>
    /// Specifies the message displayed when the food is consumed.
    /// </summary>
    [ConfigurationProperty("string?", Title = "Message", Description = "Specifies the message displayed when the food is consumed.")]
    public virtual string? Message { get; set; } = null;

    /// <summary>
    /// Specifies the alert message displayed when the food is consumed.
    /// </summary>
    [ConfigurationProperty("string?", Title = "Alert Message", Description = "Specifies the alert message displayed when the food is consumed.")]
    public virtual string? AlertMessage { get; set; } = null;

    /// <summary>
    /// Specifies the message displayed when the food is preserved rather than consumed.
    /// </summary>
    [ConfigurationProperty("string?", Title = "Preserve After Consumption Message", Description = "Specifies the message displayed when the food is preserved rather than consumed.")]
    public virtual string? PreserveAfterConsumptionMessage { get; set; } = null;
}
