using AngbandOS.Core.Interface.Configuration.Annotations;
using System.Xml.Linq;

namespace AngbandOS.Core.Interface.Configuration;

public class RaceGameConfiguration : NonCompositeSingletonGameConfiguration
{
    [ConfigurationProperty("(int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]?",
        Title = "Racial Power Description Bindings",
        Description = "Defines the racial powers displayed to the player, including their required level, title, activation cost, optional effect, ability dependency, and self-knowledge message.")]
    [ConfigurationTupleItem("Level",
        Title = "Required Level",
        Description = "Specifies the minimum character level required to use the racial power.")]
    [ConfigurationTupleItem("ShortTitle",
        Title = "Short Title",
        Description = "Specifies the short title displayed for the racial power.")]
    [ConfigurationTupleItem("CostExpressionText",
        Title = "Activation Cost Expression",
        Description = "Defines the expression used to calculate the racial power's activation cost.")]
    [ConfigurationTupleItem("Effect",
        Title = "Effect",
        Description = "Defines the optional effect associated with the racial power.")]
    [ConfigurationTupleItem("Effect.Name",
        Title = "Effect Name",
        Description = "Specifies the name of the effect.")]
    [ConfigurationTupleItem("Effect.ExpressionText",
        Title = "Effect Expression",
        Description = "Defines the expression used to calculate the effect.")]
    [ConfigurationTupleItem("BasedOnAbilityBindingKey",
        Title = "Based on Ability",
        Description = "Identifies the ability binding key on which the racial power is based.")]
    [ConfigurationTupleItem("SelfKnowledgeMessage",
        Title = "Self-Knowledge Message",
        Description = "Specifies the message displayed when the player views their knowledge of the racial power.")]
    public virtual (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings { get; set; } = null;

    [ConfigurationProperty("(int ExperienceLevel, string ItemEnhancementBindingKey)[]?",
        Title = "Experience Level and Enhancement Bindings",
        Description = "Defines the item enhancement binding key associated with each experience level.")]
    [ConfigurationTupleItem("ExperienceLevel",
        Title = "Experience Level",
        Description = "The experience level at which the item enhancement becomes available.")]
    [ConfigurationTupleItem("ItemEnhancementBindingKey",
        Title = "Item Enhancement Binding Key",
        Description = "Identifies the item enhancement binding associated with the experience level.")]
    public virtual (int ExperienceLevel, string ItemEnhancementBindingKey)[]? ExperienceLevelAndEnhancementBindingTuples { get; set; } = null;

    [ConfigurationProperty("int",
        Title = "Age Range",
        Description = "Defines the range of possible starting ages for characters of this race.")]
    public virtual int AgeRange { get; set; }

    [ConfigurationProperty("int",
        Title = "Base Age",
        Description = "Defines the minimum starting age for characters of this race.")]
    public virtual int BaseAge { get; set; }

    [ConfigurationProperty("int",
        Title = "Melee To-Hit",
        Description = "Defines the race's bonus or penalty to melee attack accuracy.")]
    public virtual int MeleeToHit { get; set; }

    [ConfigurationProperty("int",
        Title = "Ranged To-Hit",
        Description = "Defines the race's bonus or penalty to ranged attack accuracy.")]
    public virtual int RangedToHit { get; set; }

    [ConfigurationProperty("string[]",
        Title = "Available Character Classes",
        Description = "Specifies the character classes that can be selected when creating a character of this race.")]
    public virtual string[] RandomSelectionAvailableCharacterClassesBindingKeys { get; set; }

    [ConfigurationProperty("int",
        Title = "Experience Factor",
        Description = "Defines the experience multiplier used to determine how much experience characters of this race need to advance in level.")]
    public virtual int ExperienceFactor { get; set; }

    [ConfigurationProperty("int",
        Title = "Hit Die Bonus",
        Description = "Defines the additional hit points characters of this race receive when determining their maximum health.")]
    public virtual int HitDieBonus { get; set; }

    [ConfigurationProperty("int",
        Title = "Infravision",
        Description = "Defines the race's infravision range, determining how far characters can see heat-emitting creatures in darkness.")]
    public virtual int InfraVision { get; set; }

    [ConfigurationProperty("string",
        Title = "Title",
        Description = "Defines the display name of the race.")]
    public virtual string Title { get; set; }

    [ConfigurationProperty("string",
        Title = "Description",
        Description = "Defines the multi-line description displayed for the race. Supports up to six lines and word-breaking macros.")]
    public virtual string Description { get; set; }

    [ConfigurationProperty("int",
        Title = "Background Chart",
        Description = "Specifies the player history chart used to generate the backstory fragments associated with this race during character creation.")]
    public virtual int Chart { get; set; }

    [ConfigurationProperty("string",
        Title = "Name Syllable Set",
        Description = "Specifies the name syllable set used to generate character names for this race.")]
    public virtual string GenerateNameSyllableSetBindingKey { get; set; }

    [ConfigurationProperty("bool",
        Title = "Rests Until Dusk",
        Description = "Determines whether characters of this race rest until dusk instead of dawn.")]
    public virtual bool RestsTillDuskInsteadOfDawn { get; set; } = false;

    [ConfigurationProperty("bool",
        Title = "Burned by Sunlight",
        Description = "Determines whether characters of this race take damage when exposed to sunlight.")]
    public virtual bool IsBurnedBySunlight { get; set; } = false;

    [ConfigurationProperty("string?",
        Title = "Turn Completed Script",
        Description = "Specifies the script executed after a turn is completed, allowing the race to apply special effects during world processing.")]
    public virtual string? TurnCompletedScriptBindingKey { get; set; } = null;

    [ConfigurationProperty("string?",
        Title = "Disable Regeneration Condition",
        Description = "Specifies the condition that determines whether characters of this race are prevented from regenerating health.")]
    public virtual string? DisableRegenerationConditionalBindingKey { get; set; } = null;

    [ConfigurationProperty("bool",
        Title = "Damaged by Darkness",
        Description = "Determines whether characters of this race take damage from darkness.")]
    public virtual bool IsDamagedByDarkness { get; set; } = true;

    [ConfigurationProperty("(string? ItemFactoryBindingKey, string SustenanceScriptsBindingKey)[]?",
        Title = "Sustenance Scripts",
        Description = "Defines the scripts used to apply sustenance when consuming food, optionally restricting each script to a particular item factory.")]
    public virtual (string? ItemFactoryBindingKey, string SustenanceScriptsBindingKey)[]? SustenanceScriptsBindings { get; set; } = null;

    [ConfigurationProperty("(int Chance1In, string SmashMessage)?",
        Title = "Smash After Consumption",
        Description = "Defines the one-in-X chance that an item is smashed after consumption and the message displayed when it happens. When null, consumed items are not smashed.")]
    public virtual (int Chance1In, string SmashMessage)? SmashAfterConsumptionChanceAndMessage { get; set; } = null;

    [ConfigurationProperty("int?",
        Title = "Bleeding Immunity Level",
        Description = "Specifies the experience level at which characters of this race become immune to bleeding. A value of 1 grants immunity from the beginning, while null means the race never gains immunity.")]
    public virtual int? ImmuneToBleedingAtLevel { get; set; } = null;

    [ConfigurationProperty("bool",
        Title = "Negates Nether Resistance",
        Description = "Determines whether the race is susceptible to nether damage that bypasses most nether resistance.")]
    public virtual bool NegatesNetherResistance { get; set; } = false;

    [ConfigurationProperty("bool",
        Title = "Restores Health When Projecting Nether",
        Description = "Determines whether characters of this race recover health when projecting nether.")]
    public virtual bool ProjectingNetherRestoresHealth { get; set; } = false;

    [ConfigurationProperty("bool",
        Title = "Ethereal",
        Description = "Determines whether characters of this race can pass through walls.")]
    public virtual bool IsEthereal { get; set; } = false;

    [ConfigurationProperty("string?",
        Title = "Racial Power Script",
        Description = "Specifies the script that implements the additional racial powers available to characters of this race. When null, the race has no additional racial power script.")]
    public virtual string? RacialPowerScriptBindingKey { get; set; } = null;

    [ConfigurationProperty("bool",
        Title = "Outfits with Scrolls of Light",
        Description = "Determines whether characters of this race automatically receive scrolls of light when starting the game.")]
    public virtual bool OutfitsWithScrollsOfLight { get; set; } = false;

    [ConfigurationProperty("bool",
        Title = "Automatically Gains First-Level Mutation",
        Description = "Determines whether characters of this race automatically receive the first-level mutation when created.")]
    public virtual bool AutomaticallyGainsFirstLevelMutationAtBirth { get; set; } = false;

    [ConfigurationProperty("string",
        Title = "Sanity Blast Immunity Chance",
        Description = "Defines the percentage chance that characters of this race are immune to a sanity blast. A value of 0 means no immunity, while 100 means complete immunity. Supports expressions that can depend on the player's level.")]
    public virtual string ChanceOfSanityBlastImmunityExpressionText { get; set; } = "0";

    [ConfigurationProperty("bool",
        Title = "Can Be Stunned",
        Description = "Determines whether characters of this race can be stunned by attacks and other game effects.")]
    public virtual bool CanBeStunned { get; set; } = true;
}
