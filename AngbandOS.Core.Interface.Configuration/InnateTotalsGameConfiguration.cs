using AngbandOS.Core.Interface.Configuration.Annotations;

namespace AngbandOS.Core.Interface.Configuration;

public class InnateTotalsGameConfiguration : CompositeSingletonGameConfiguration
{
    public override string?[] CompositeKeys => new string?[] { CharacterClassBindingKey, RaceBindingKey };

    [ConfigurationProperty("string?",
        Title = "Character Class Binding Key",
        Description = "The binding key of the character class associated with these innate totals.")]
    public virtual string? CharacterClassBindingKey { get; set; } = null;

    [ConfigurationProperty("string?",
        Title = "Race Binding Key",
        Description = "The binding key of the race associated with these innate totals.")]
    public virtual string? RaceBindingKey { get; set; } = null;

    [ConfigurationProperty("int",
        Title = "Minimum Prime Ability Score",
        Description = "Minimum starting innate score for the class’s primary ability, before bonuses. Enter the linear value directly (140 displays as 14). At least one starting score must meet this minimum after the innate limits are applied.")]
    public virtual int MinimumPrimeAbilityScore { get; set; } = 140;

    [ConfigurationProperty("int[]",
        Title = "Maximum Innates",
        Description = "Starting innate ability scores in linear tenths. Character creation assigns one value to each ability.")]
    public virtual int[] MaxInnates { get; set; }
}