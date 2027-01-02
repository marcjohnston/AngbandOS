using AngbandOS.Core.Interface.Configuration.Annotations;
using System.Reflection;

namespace AngbandOS.Core.Interface.Configuration;

/// <summary>
/// Represents an interface that describes the configuration data that the GameServer.Play method accepts.  This configuration data is used to completely
/// configure a new game.  Use the ConfigurationMetadata object to get metadata details that can be used to generate configuration data.
/// </summary>
public class GameConfiguration
{
    public GameConfiguration()
    {
        // Dynamically load the game configuration with all singletons found in the containing assembly.
        Assembly assembly = GetType().Assembly;
        MergeAllSingletonsFromAssembly(this, assembly);
    }

    /// <summary>
    /// Returns a string representation for composite key.  The returned key is compliant for filenames and ensures keys do not collide in namespace.
    /// </summary>
    /// <param name="keys"></param>
    /// <returns></returns>
    public static string GetCompositeKey(params string?[] keys)
    {
        const char wildCardCharacter = '~';
        const char keyDelimiter = '-';
        string compositeKey = "";
        foreach (string? key in keys)
        {
            if (String.IsNullOrEmpty(key))
            {
                compositeKey = $"{StringLibrary.DelimitIf(compositeKey, keyDelimiter, wildCardCharacter)}";
            }
            else
            {
                if (key.Contains("-") || key.Contains(wildCardCharacter))
                {
                    throw new Exception($"The singleton key {key} presented for composite generation cannot contain the reserved character '{keyDelimiter}' or '{wildCardCharacter}'.");
                }
                compositeKey = $"{StringLibrary.DelimitIf(compositeKey, keyDelimiter, key)}";
            }
        }
        return compositeKey;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="keys"></param>
    /// <returns>
    /// This version is used by the <see cref="OutfitManifest"/> because the bindings have equalities with them.
    /// </returns>
    public static string GetCompositeKey(params (string[]? value, bool isEqual)?[] keys)
    {
        const string nullToken = "";
        const string wildCardToken = "~";
        const string keyDelimiter = "_";
        string compositeKey = "";
        string currentDelimiter = "";
        foreach ((string[]? MatchValues, bool IsEqual)? key in keys)
        {
            compositeKey = $"{compositeKey}{currentDelimiter}";
            currentDelimiter = keyDelimiter;

            // Check to see if the key represents a wildcard--match both null and all non-null values.
            if (key is null)
            {
                compositeKey = $"{compositeKey}{wildCardToken}";
            }
            else
            {
                // Test to ensure compliance for the unique key.
                //if (key.Value == "")
                //{
                //    throw new Exception($"Blank singleton key value are not supported for composite generation.");
                //}
                //if (keyDelimiter != "" && value.Contains(keyDelimiter) || wildCardToken != "" && value.Contains(wildCardToken) || nullToken != "" && value.Contains(nullToken))
                //{
                //    throw new Exception($"The singleton key value {value} presented for composite generation is invalid.");
                //}
                if (key.Value.MatchValues is null)
                {
                    compositeKey = $"{compositeKey}{nullToken}";
                }
                else
                {
                    compositeKey = $"{compositeKey}{(key.Value.IsEqual ? "+" : "-")}";
                    foreach (string matchValue in key.Value.MatchValues)
                    {
                        compositeKey = $"{compositeKey}{matchValue}";
                    }
                }
            }

        }
        return compositeKey;
    }

    private static T[] LoadFromAssembly<T>(Assembly assembly) where T : class, new()
    {
        List<T> singletonsList = new List<T>();

        foreach (var type in assembly.GetTypes())
        {
            if (typeof(T).IsAssignableFrom(type))
            {
                T? singleton = (T?)Activator.CreateInstance(type);
                if (singleton is null)
                {
                    throw new Exception("Error in LoadFromAssembly generating singleton.");
                }
                singletonsList.Add(singleton);
            }
        }
        return singletonsList.ToArray();
    }

    public static void MergeAllSingletonsFromAssembly(GameConfiguration gameConfiguration, Assembly assembly)
    {
        gameConfiguration.AbilityScoreScripts = LoadFromAssembly<AbilityScoreScriptGameConfiguration>(assembly);
        gameConfiguration.Activations = LoadFromAssembly<ActivationGameConfiguration>(assembly);
        gameConfiguration.Animations = LoadFromAssembly<AnimationGameConfiguration>(assembly);
        gameConfiguration.ArtifactBiasAttributes = LoadFromAssembly<ArtifactBiasNullableReferenceAttributeGameConfiguration>(assembly);
        gameConfiguration.ArtifactBiasWeightedRandoms = LoadFromAssembly<ArtifactBiasWeightedRandomGameConfiguration>(assembly);
        gameConfiguration.Attacks = LoadFromAssembly<AttackGameConfiguration>(assembly);
        gameConfiguration.AttributeFilters = LoadFromAssembly<AttributeFilterGameConfiguration>(assembly);
        gameConfiguration.CauseWoundsMonsterSpells = LoadFromAssembly<CauseWoundsMonsterSpellGameConfiguration>(assembly);
        gameConfiguration.CharacterClassAbilities = LoadFromAssembly<CharacterClassAbilityGameConfiguration>(assembly);
        gameConfiguration.CharacterClassAndRaceInnateTotals = LoadFromAssembly<InnateTotalsGameConfiguration>(assembly);
        gameConfiguration.ChestTrapCombinations = LoadFromAssembly<ChestTrapCombinationGameConfiguration>(assembly);
        gameConfiguration.ChestTraps = LoadFromAssembly<ChestTrapGameConfiguration>(assembly);
        gameConfiguration.ClassSpells = LoadFromAssembly<CharacterClassSpellGameConfiguration>(assembly);
        gameConfiguration.ColorEnumAttributes = LoadFromAssembly<ColorEnumAttributeGameConfiguration>(assembly);
        gameConfiguration.ConditionalScripts = LoadFromAssembly<ConditionalScriptGameConfiguration>(assembly);
        gameConfiguration.ConditionalWidgets = LoadFromAssembly<ConditionalWidgetGameConfiguration>(assembly);
        gameConfiguration.DamageLearnedKnowledges = LoadFromAssembly<DamageLearnedKnowledgeGameConfiguration>(assembly);
        gameConfiguration.DateWidgets = LoadFromAssembly<DateWidgetGameConfiguration>(assembly);
        gameConfiguration.DungeonGuardians = LoadFromAssembly<DungeonGuardianGameConfiguration>(assembly);
        gameConfiguration.Dungeons = LoadFromAssembly<DungeonGameConfiguration>(assembly);
        gameConfiguration.DurationLearnedKnowledges = LoadFromAssembly<DurationLearnedKnowledgeGameConfiguration>(assembly);
        gameConfiguration.ExperienceLearnedKnowledges = LoadFromAssembly<ExperienceLearnedKnowledgeGameConfiguration>(assembly);
        gameConfiguration.GameCommands = LoadFromAssembly<GameCommandGameConfiguration>(assembly);
        gameConfiguration.GameMessageWidgets = LoadFromAssembly<GameMessageWidgetGameConfiguration>(assembly);
        gameConfiguration.ExceptionalNotations = LoadFromAssembly<ExceptionalNotationGameConfiguration>(assembly);
        gameConfiguration.WeightedAdjustments = LoadFromAssembly<WeightedAdjustmentGameConfiguration>(assembly);
        gameConfiguration.Genders = LoadFromAssembly<GenderGameConfiguration>(assembly);
        gameConfiguration.Gods = LoadFromAssembly<GodGameConfiguration>(assembly);
        gameConfiguration.HelpGroups = LoadFromAssembly<HelpGroupGameConfiguration>(assembly);
        gameConfiguration.IntWidgets = LoadFromAssembly<IntWidgetGameConfiguration>(assembly);
        gameConfiguration.ItemClasses = LoadFromAssembly<ItemClassGameConfiguration>(assembly);
        gameConfiguration.ItemEnhancements = LoadFromAssembly<ItemEnhancementGameConfiguration>(assembly);
        gameConfiguration.ItemEnhancementWeightedRandoms = LoadFromAssembly<ItemEnhancementWeightedRandomGameConfiguration>(assembly);
        gameConfiguration.ItemFactories = LoadFromAssembly<ItemFactoryGameConfiguration>(assembly);
        gameConfiguration.ItemFactoryWeightedRandoms = LoadFromAssembly<ItemFactoryWeightedRandomGameConfiguration>(assembly);
        gameConfiguration.ItemFilters = LoadFromAssembly<ItemFilterGameConfiguration>(assembly);
        gameConfiguration.ItemFlavors = LoadFromAssembly<ItemFlavorGameConfiguration>(assembly);
        gameConfiguration.ItemIdentifications = LoadFromAssembly<ItemIdentificationGameConfiguration>(assembly);
        gameConfiguration.LabelWidgets = LoadFromAssembly<LabelWidgetGameConfiguration>(assembly);
        gameConfiguration.MappedItemEnhancements = LoadFromAssembly<MappedItemEnhancementGameConfiguration>(assembly);
        gameConfiguration.MappedSpellScripts = LoadFromAssembly<MappedSpellScriptGameConfiguration>(assembly);
        gameConfiguration.MapWidgets = LoadFromAssembly<MapWidgetGameConfiguration>(assembly);
        gameConfiguration.MartialArtsAttacks = LoadFromAssembly<MartialArtsAttackGameConfiguration>(assembly);
        gameConfiguration.MaxRangedWidgets = LoadFromAssembly<MaxRangedWidgetGameConfiguration>(assembly);
        gameConfiguration.MonsterRaces = LoadFromAssembly<MonsterRaceGameConfiguration>(assembly);
        gameConfiguration.NullableStringsTextAreaWidgets = LoadFromAssembly<TextWidgetGameConfiguration>(assembly);
        gameConfiguration.OrAttributes = LoadFromAssembly<BitwiseOrAttributeGameConfiguration>(assembly);
        gameConfiguration.OutfitManifests = LoadFromAssembly<OutfitManifestGameConfiguration>(assembly);
        gameConfiguration.Patrons = LoadFromAssembly<PatronGameConfiguration>(assembly);
        gameConfiguration.PhysicalAttributeSets = LoadFromAssembly<PhysicalAttributeSetGameConfiguration>(assembly);
        gameConfiguration.Plurals = LoadFromAssembly<PluralGameConfiguration>(assembly);
        gameConfiguration.ProductOfSumsBoolFunctions = LoadFromAssembly<ConditionalGameConfiguration>(assembly);
        gameConfiguration.ProjectileGraphics = LoadFromAssembly<ProjectileGraphicGameConfiguration>(assembly);
        gameConfiguration.ProjectileMonsterSpells = LoadFromAssembly<ProjectileMonsterSpellGameConfiguration>(assembly);
        gameConfiguration.Projectiles = LoadFromAssembly<ProjectileGameConfiguration>(assembly);
        gameConfiguration.ProjectileScripts = LoadFromAssembly<ProjectileScriptGameConfiguration>(assembly);
        gameConfiguration.ProjectileWeightedRandomScripts = LoadFromAssembly<ProjectileScriptWeightedRandomGameConfiguration>(assembly);
        gameConfiguration.RaceAbilities = LoadFromAssembly<RaceAbilityGameConfiguration>(assembly);
        gameConfiguration.Races = LoadFromAssembly<RaceGameConfiguration>(assembly);
        gameConfiguration.RaceGenders = LoadFromAssembly<RaceGenderGameConfiguration>(assembly);
        gameConfiguration.RacialPowers = LoadFromAssembly<RacePowerGameConfiguration>(assembly);
        gameConfiguration.RacialPowerTests = LoadFromAssembly<RacialPowerTestGameConfiguration>(assembly);
        gameConfiguration.RangedWeaponBonuses = LoadFromAssembly<RangedWeaponBonusGameConfiguration>(assembly);
        gameConfiguration.RangedWidgets = LoadFromAssembly<RangedWidgetGameConfiguration>(assembly);
        gameConfiguration.RangeLearnedKnowledges = LoadFromAssembly<RangeLearnedKnowledgeGameConfiguration>(assembly);
        gameConfiguration.RealmCharacterClasses = LoadFromAssembly<RealmCharacterClassGameConfiguration>(assembly);
        gameConfiguration.Realms = LoadFromAssembly<RealmGameConfiguration>(assembly);
        gameConfiguration.RechargeItemScripts = LoadFromAssembly<RechargeItemScriptGameConfiguration>(assembly);
        gameConfiguration.RenderMessageScripts = LoadFromAssembly<RenderMessageScriptGameConfiguration>(assembly);
        gameConfiguration.ScriptMonsterSpells = LoadFromAssembly<ScriptMonsterSpellGameConfiguration>(assembly);
        gameConfiguration.ScriptsAttributes = LoadFromAssembly<ScriptsAttributeGameConfiguration>(assembly);
        gameConfiguration.Shopkeepers = LoadFromAssembly<ShopkeeperGameConfiguration>(assembly);
        gameConfiguration.Spells = LoadFromAssembly<SpellGameConfiguration>(assembly);
        gameConfiguration.StoreCommands = LoadFromAssembly<StoreCommandGameConfiguration>(assembly);
        gameConfiguration.StoreFactories = LoadFromAssembly<StoreFactoryGameConfiguration>(assembly);
        gameConfiguration.StringAttributes = LoadFromAssembly<StringNullableReferenceAttributeGameConfiguration>(assembly);
        gameConfiguration.StringWidgets = LoadFromAssembly<StringWidgetGameConfiguration>(assembly);
        gameConfiguration.SumAttributes = LoadFromAssembly<SummationAttributeGameConfiguration>(assembly);
        gameConfiguration.SummonMonsterSpells = LoadFromAssembly<SummonMonsterSpellGameConfiguration>(assembly);
        gameConfiguration.SummonScripts = LoadFromAssembly<SummonScriptGameConfiguration>(assembly);
        gameConfiguration.SummonWeightedRandoms = LoadFromAssembly<SummonWeightedRandomGameConfiguration>(assembly);
        gameConfiguration.SustenanceScripts = LoadFromAssembly<SustenanceScriptGameConfiguration>(assembly);
        gameConfiguration.SyllableSets = LoadFromAssembly<SyllableSetGameConfiguration>(assembly);
        gameConfiguration.Symbols = LoadFromAssembly<SymbolGameConfiguration>(assembly);
        gameConfiguration.Talents = LoadFromAssembly<TalentGameConfiguration>(assembly);
        gameConfiguration.TeleportSelfScripts = LoadFromAssembly<TeleportSelfScriptGameConfiguration>(assembly);
        gameConfiguration.Tiles = LoadFromAssembly<TileGameConfiguration>(assembly);
        gameConfiguration.TimerScripts = LoadFromAssembly<TimerScriptGameConfiguration>(assembly);
        gameConfiguration.TimeWidgets = LoadFromAssembly<TimeWidgetGameConfiguration>(assembly);
        gameConfiguration.Towns = LoadFromAssembly<TownGameConfiguration>(assembly);
        gameConfiguration.Vaults = LoadFromAssembly<VaultGameConfiguration>(assembly);
        gameConfiguration.Views = LoadFromAssembly<ViewGameConfiguration>(assembly);
        gameConfiguration.WizardCommands = LoadFromAssembly<WizardCommandGameConfiguration>(assembly);
    }

    [ConfigurationCollection(
        "Towns",
        Title = "Towns",
        Summary = "Null to load towns from the assembly; otherwise a collection of towns to load into the SingletonRepository.",
        EntityNounTitle = "Town")]
    public virtual TownGameConfiguration[]? Towns { get; set; } = null;

    [ConfigurationCollection(
        "Shopkeepers",
        Title = "Shopkeepers",
        Summary = "Collection of shopkeeper configurations.",
        EntityNounTitle = "Shopkeeper")]
    public virtual ShopkeeperGameConfiguration[]? Shopkeepers { get; set; } = null;

    [ConfigurationCollection(
        "GameCommands",
        Title = "Game Commands",
        Summary = "Collection of game command configurations.",
        EntityNounTitle = "Game Command")]
    public virtual GameCommandGameConfiguration[]? GameCommands { get; set; } = null;

    [ConfigurationCollection(
        "StoreCommands",
        Title = "Store Commands",
        Summary = "Collection of store command configurations.",
        EntityNounTitle = "Store Command")]
    public virtual StoreCommandGameConfiguration[]? StoreCommands { get; set; } = null;

    [ConfigurationCollection(
        "HelpGroups",
        Title = "Help Groups",
        Summary = "Collection of help group configurations.",
        EntityNounTitle = "Help Group")]
    public virtual HelpGroupGameConfiguration[]? HelpGroups { get; set; } = null;

    [ConfigurationCollection(
        "MonsterRaces",
        Title = "Monster Races",
        Summary = "Collection of monster race configurations.",
        EntityNounTitle = "Monster Race")]
    public virtual MonsterRaceGameConfiguration[]? MonsterRaces { get; set; } = null;

    [ConfigurationCollection(
        "OutfitManifests",
        Title = "Outfit Manifests",
        Summary = "Collection of outfit manifest configurations.",
        EntityNounTitle = "Outfit Manifest")]
    public virtual OutfitManifestGameConfiguration[]? OutfitManifests { get; set; } = null;

    [ConfigurationCollection(
        "Symbols",
        Title = "Symbols",
        Summary = "Collection of symbol configurations.",
        EntityNounTitle = "Symbol")]
    public virtual SymbolGameConfiguration[]? Symbols { get; set; } = null;

    [ConfigurationCollection(
        "Vaults",
        Title = "Vaults",
        Summary = "Collection of vault configurations.",
        EntityNounTitle = "Vault")]
    public virtual VaultGameConfiguration[]? Vaults { get; set; } = null;

    [ConfigurationCollection(
        "DungeonGuardians",
        Title = "Dungeon Guardians",
        Summary = "Collection of dungeon guardian configurations.",
        EntityNounTitle = "Dungeon Guardian")]
    public virtual DungeonGuardianGameConfiguration[]? DungeonGuardians { get; set; } = null;

    [ConfigurationCollection(
        "DamageLearnedKnowledges",
        Title = "Damage Learned Knowledges",
        Summary = "Collection of damage learned-knowledge configurations.",
        EntityNounTitle = "Damage Learned Knowledge")]
    public virtual DamageLearnedKnowledgeGameConfiguration[]? DamageLearnedKnowledges { get; set; } = null;

    [ConfigurationCollection(
        "DurationLearnedKnowledges",
        Title = "Duration Learned Knowledges",
        Summary = "Collection of duration learned-knowledge configurations.",
        EntityNounTitle = "Duration Learned Knowledge")]
    public virtual DurationLearnedKnowledgeGameConfiguration[]? DurationLearnedKnowledges { get; set; } = null;

    [ConfigurationCollection(
        "RangeLearnedKnowledges",
        Title = "Range Learned Knowledges",
        Summary = "Collection of range learned-knowledge configurations.",
        EntityNounTitle = "Range Learned Knowledge")]
    public virtual RangeLearnedKnowledgeGameConfiguration[]? RangeLearnedKnowledges { get; set; } = null;

    [ConfigurationCollection(
        "ExperienceLearnedKnowledges",
        Title = "Experience Learned Knowledges",
        Summary = "Collection of experience learned-knowledge configurations.",
        EntityNounTitle = "Experience Learned Knowledge")]
    public virtual ExperienceLearnedKnowledgeGameConfiguration[]? ExperienceLearnedKnowledges { get; set; } = null;

    [ConfigurationCollection(
        "Dungeons",
        Title = "Dungeons",
        Summary = "Collection of dungeon configurations.",
        EntityNounTitle = "Dungeon")]
    public virtual DungeonGameConfiguration[]? Dungeons { get; set; } = null;

    [ConfigurationCollection(
        "StoreFactories",
        Title = "Store Factories",
        Summary = "Factories used to create stores within towns.",
        EntityNounTitle = "Store Factory")]
    public virtual StoreFactoryGameConfiguration[]? StoreFactories { get; set; } = null;

    [ConfigurationCollection(
        "ProjectileGraphics",
        Title = "Projectile Graphics",
        Summary = "Collection of projectile graphic configurations.",
        EntityNounTitle = "Projectile Graphic")]
    public virtual ProjectileGraphicGameConfiguration[]? ProjectileGraphics { get; set; } = null;

    [ConfigurationCollection(
        "ItemFlavors",
        Title = "Item Flavors",
        Summary = "Collection of item flavor configurations.",
        EntityNounTitle = "Item Flavor")]
    public virtual ItemFlavorGameConfiguration[]? ItemFlavors { get; set; } = null;

    [ConfigurationCollection(
        "ClassSpells",
        Title = "Class Spells",
        Summary = "Collection of character class spell configurations.",
        EntityNounTitle = "Character Class Spell")]
    public virtual CharacterClassSpellGameConfiguration[]? ClassSpells { get; set; } = null;

    [ConfigurationCollection(
        "WizardCommands",
        Title = "Wizard Commands",
        Summary = "Collection of wizard command configurations.",
        EntityNounTitle = "Wizard Command")]
    public virtual WizardCommandGameConfiguration[]? WizardCommands { get; set; } = null;

    [ConfigurationCollection(
        "Tiles",
        Title = "Tiles",
        Summary = "Collection of tile configurations.",
        EntityNounTitle = "Tile")]
    public virtual TileGameConfiguration[]? Tiles { get; set; } = null;

    [ConfigurationCollection(
        "Animations",
        Title = "Animations",
        Summary = "Collection of animation configurations.",
        EntityNounTitle = "Animation")]
    public virtual AnimationGameConfiguration[]? Animations { get; set; } = null;

    [ConfigurationCollection(
        "Spells",
        Title = "Spells",
        Summary = "Collection of spell configurations.",
        EntityNounTitle = "Spell")]
    public virtual SpellGameConfiguration[]? Spells { get; set; } = null;

    [ConfigurationCollection(
        "Plurals",
        Title = "Plurals",
        Summary = "Collection of pluralization configurations.",
        EntityNounTitle = "Plural")]
    public virtual PluralGameConfiguration[]? Plurals { get; set; } = null;

    [ConfigurationCollection(
        "Attacks",
        Title = "Attacks",
        Summary = "Collection of attack configurations.",
        EntityNounTitle = "Attack")]
    public virtual AttackGameConfiguration[]? Attacks { get; set; } = null;

    [ConfigurationCollection(
        "AttributeFilters",
        Title = "Attribute Filters",
        Summary = "Collection of attribute filter configurations.",
        EntityNounTitle = "Attribute Filter")]
    public virtual AttributeFilterGameConfiguration[]? AttributeFilters { get; set; } = null;

    [ConfigurationCollection(
        "OrAttributes",
        Title = "Or Attributes",
        Summary = "Collection of bitwise-or attribute configurations.",
        EntityNounTitle = "Bitwise-Or Attribute")]
    public virtual BitwiseOrAttributeGameConfiguration[]? OrAttributes { get; set; } = null;

    [ConfigurationCollection(
        "SumAttributes",
        Title = "Sum Attributes",
        Summary = "Collection of summation attribute configurations.",
        EntityNounTitle = "Summation Attribute")]
    public virtual SummationAttributeGameConfiguration[]? SumAttributes { get; set; } = null;

    [ConfigurationCollection(
        "ScriptsAttributes",
        Title = "Scripts Attributes",
        Summary = "Collection of scripts attribute configurations.",
        EntityNounTitle = "Scripts Attribute")]
    public virtual ScriptsAttributeGameConfiguration[]? ScriptsAttributes { get; set; } = null;

    [ConfigurationCollection(
        "ColorEnumAttributes",
        Title = "Color Enum Attributes",
        Summary = "Collection of color-enum attribute configurations.",
        EntityNounTitle = "Color Enum Attribute")]
    public virtual ColorEnumAttributeGameConfiguration[]? ColorEnumAttributes { get; set; } = null;

    [ConfigurationCollection(
        "ArtifactBiasAttributes",
        Title = "Artifact Bias Attributes",
        Summary = "Collection of artifact-bias attribute configurations.",
        EntityNounTitle = "Artifact Bias Attribute")]
    public virtual ArtifactBiasNullableReferenceAttributeGameConfiguration[]? ArtifactBiasAttributes { get; set; } = null;

    [ConfigurationCollection(
        "StringAttributes",
        Title = "String Attributes",
        Summary = "Collection of string attribute configurations.",
        EntityNounTitle = "String Attribute")]
    public virtual StringNullableReferenceAttributeGameConfiguration[]? StringAttributes { get; set; } = null;

    [ConfigurationCollection(
        "Gods",
        Title = "Gods",
        Summary = "Collection of god configurations.",
        EntityNounTitle = "God")]
    public virtual GodGameConfiguration[]? Gods { get; set; } = null;

    [ConfigurationCollection(
        "SyllableSets",
        Title = "Syllable Sets",
        Summary = "Collection of syllable set configurations.",
        EntityNounTitle = "Syllable Set")]
    public virtual SyllableSetGameConfiguration[]? SyllableSets { get; set; } = null;

    [ConfigurationCollection(
        "Projectiles",
        Title = "Projectiles",
        Summary = "Collection of projectile configurations.",
        EntityNounTitle = "Projectile")]
    public virtual ProjectileGameConfiguration[]? Projectiles { get; set; } = null;

    [ConfigurationCollection(
        "ProjectileScripts",
        Title = "Projectile Scripts",
        Summary = "Collection of projectile script configurations.",
        EntityNounTitle = "Projectile Script")]
    public virtual ProjectileScriptGameConfiguration[]? ProjectileScripts { get; set; } = null;

    [ConfigurationCollection(
        "MonsterSpells",
        Title = "Projectile Monster Spells",
        Summary = "Collection of projectile monster spell configurations.",
        EntityNounTitle = "Projectile Monster Spell")]
    public virtual ProjectileMonsterSpellGameConfiguration[]? ProjectileMonsterSpells { get; set; } = null;

    [ConfigurationCollection(
        "MonsterSpells",
        Title = "Cause Wounds Monster Spells",
        Summary = "Collection of cause-wounds monster spell configurations.",
        EntityNounTitle = "Cause Wounds Monster Spell")]
    public virtual CauseWoundsMonsterSpellGameConfiguration[]? CauseWoundsMonsterSpells { get; set; } = null;

    [ConfigurationCollection(
        "MonsterSpells",
        Title = "Script Monster Spells",
        Summary = "Collection of script monster spell configurations.",
        EntityNounTitle = "Script Monster Spell")]
    public virtual ScriptMonsterSpellGameConfiguration[]? ScriptMonsterSpells { get; set; } = null;

    [ConfigurationCollection(
        "MonsterSpells",
        Title = "Summon Monster Spells",
        Summary = "Collection of summon monster spell configurations.",
        EntityNounTitle = "Summon Monster Spell")]
    public virtual SummonMonsterSpellGameConfiguration[]? SummonMonsterSpells { get; set; } = null;

    [ConfigurationCollection(
        "ArtifactBiasWeightedRandoms",
        Title = "Artifact Bias Weighted Randoms",
        Summary = "Collection of artifact-bias weighted-random configurations.",
        EntityNounTitle = "Artifact Bias Weighted Random")]
    public virtual ArtifactBiasWeightedRandomGameConfiguration[]? ArtifactBiasWeightedRandoms { get; set; } = null;

    [ConfigurationCollection(
        "ItemClasses",
        Title = "Item Classes",
        Summary = "Collection of item class configurations.",
        EntityNounTitle = "Item Class")]
    public virtual ItemClassGameConfiguration[]? ItemClasses { get; set; } = null;

    [ConfigurationCollection(
        "ItemEnhancements",
        Title = "Item Enhancements",
        Summary = "Collection of item enhancement configurations.",
        EntityNounTitle = "Item Enhancement")]
    public virtual ItemEnhancementGameConfiguration[]? ItemEnhancements { get; set; } = null;

    [ConfigurationCollection(
        "ItemEnhancementWeightedRandoms",
        Title = "Item Enhancement Weighted Randoms",
        Summary = "Collection of item-enhancement weighted-random configurations.",
        EntityNounTitle = "Item Enhancement Weighted Random")]
    public virtual ItemEnhancementWeightedRandomGameConfiguration[]? ItemEnhancementWeightedRandoms { get; set; } = null;

    [ConfigurationCollection(
        "ItemIdentifications",
        Title = "Item Identifications",
        Summary = "Collection of item identification configurations.",
        EntityNounTitle = "Item Identification")]
    public virtual ItemIdentificationGameConfiguration[]? ItemIdentifications { get; set; } = null;

    [ConfigurationCollection(
        "ItemFactories",
        Title = "Item Factories",
        Summary = "Collection of item factory configurations.",
        EntityNounTitle = "Item Factory")]
    public virtual ItemFactoryGameConfiguration[]? ItemFactories { get; set; } = null;

    [ConfigurationCollection(
        "ProjectileWeightedRandomScripts",
        Title = "Projectile Weighted Random Scripts",
        Summary = "Collection of projectile-weighted-random script configurations.",
        EntityNounTitle = "Projectile Script Weighted Random")]
    public virtual ProjectileScriptWeightedRandomGameConfiguration[]? ProjectileWeightedRandomScripts { get; set; } = null;

    [ConfigurationCollection(
        "Widgets",
        Title = "Conditional Widgets",
        Summary = "Collection of conditional widget configurations.",
        EntityNounTitle = "Conditional Widget")]
    public virtual ConditionalWidgetGameConfiguration[]? ConditionalWidgets { get; set; } = null;

    [ConfigurationCollection(
        "Widgets",
        Title = "Date Widgets",
        Summary = "Collection of date widget configurations.",
        EntityNounTitle = "Date Widget")]
    public virtual DateWidgetGameConfiguration[]? DateWidgets { get; set; } = null;

    [ConfigurationCollection(
        "Widgets",
        Title = "Int Widgets",
        Summary = "Collection of int widget configurations.",
        EntityNounTitle = "Int Widget")]
    public virtual IntWidgetGameConfiguration[]? IntWidgets { get; set; } = null;

    [ConfigurationCollection(
        "Widgets",
        Title = "Map Widgets",
        Summary = "Collection of map widget configurations.",
        EntityNounTitle = "Map Widget")]
    public virtual MapWidgetGameConfiguration[]? MapWidgets { get; set; } = null;

    [ConfigurationCollection(
        "Widgets",
        Title = "Max Ranged Widgets",
        Summary = "Collection of max-ranged widget configurations.",
        EntityNounTitle = "Max Ranged Widget")]
    public virtual MaxRangedWidgetGameConfiguration[]? MaxRangedWidgets { get; set; } = null;

    [ConfigurationCollection(
        "Widgets",
        Title = "Ranged Widgets",
        Summary = "Collection of ranged widget configurations.",
        EntityNounTitle = "Ranged Widget")]
    public virtual RangedWidgetGameConfiguration[]? RangedWidgets { get; set; } = null;

    [ConfigurationCollection(
        "RangedWeaponBonuses",
        Title = "Ranged Weapon Bonuses",
        Summary = "Collection of ranged weapon bonus configurations.",
        EntityNounTitle = "Ranged Weapon Bonus")]
    public virtual RangedWeaponBonusGameConfiguration[]? RangedWeaponBonuses { get; set; } = null;

    [ConfigurationCollection(
        "Widgets",
        Title = "String Widgets",
        Summary = "Collection of string widget configurations.",
        EntityNounTitle = "String Widget")]
    public virtual StringWidgetGameConfiguration[]? StringWidgets { get; set; } = null;

    [ConfigurationCollection(
        "Widgets",
        Title = "Game Message Widgets",
        Summary = "Collection of game-message widget configurations.",
        EntityNounTitle = "Game Message Widget")]
    public virtual GameMessageWidgetGameConfiguration[]? GameMessageWidgets { get; set; } = null;

    [ConfigurationCollection(
        "Widgets",
        Title = "Label Widgets",
        Summary = "Collection of label widget configurations.",
        EntityNounTitle = "Label Widget")]
    public virtual LabelWidgetGameConfiguration[]? LabelWidgets { get; set; } = null;

    [ConfigurationCollection(
        "Widgets",
        Title = "Time Widgets",
        Summary = "Collection of time widget configurations.",
        EntityNounTitle = "Time Widget")]
    public virtual TimeWidgetGameConfiguration[]? TimeWidgets { get; set; } = null;

    [ConfigurationCollection(
        "Widgets",
        Title = "Nullable Strings Text Area Widgets",
        Summary = "Collection of text widget configurations used for nullable string text areas.",
        EntityNounTitle = "Text Widget")]
    public virtual TextWidgetGameConfiguration[]? NullableStringsTextAreaWidgets { get; set; } = null;

    [ConfigurationCollection(
        "Races",
        Title = "Races",
        Summary = "Collection of race configurations.",
        EntityNounTitle = "Race")]
    public virtual RaceGameConfiguration[]? Races { get; set; } = null;

    [ConfigurationCollection(
        "RaceGenders",
        Title = "Race Genders",
        Summary = "Collection of race-gender configurations.",
        EntityNounTitle = "Race Gender")]
    public virtual RaceGenderGameConfiguration[]? RaceGenders { get; set; } = null;

    [ConfigurationCollection(
        "ExceptionalNotations",
        Title = "Exceptional Notations",
        Summary = "Reusable formats for scaled integer values.",
        EntityNounTitle = "Exceptional Notation")]
    public virtual ExceptionalNotationGameConfiguration[]? ExceptionalNotations { get; set; } = null;

    [ConfigurationCollection(
        "WeightedAdjustments",
        Title = "Weighted Adjustments",
        Summary = "Reusable signed changes selected by value, severity and weight.",
        EntityNounTitle = "Weighted Adjustment")]
    public virtual WeightedAdjustmentGameConfiguration[]? WeightedAdjustments { get; set; } = null;

    [ConfigurationProperty("(string AbilityBindingKey, string IncreaseBindingKey, string DecreaseBindingKey)[]",
        Title = "Ability Adjustment Bindings",
        Description = "Assign one increase and one decrease to each ability by key. Both return signed changes in linear units.")]
    [ConfigurationTupleItem("AbilityBindingKey", Title = "Ability")]
    [ConfigurationTupleItem("IncreaseBindingKey", Title = "Increase", ForeignCollectionName = nameof(GameConfiguration.WeightedAdjustments), Inline = false)]
    [ConfigurationTupleItem("DecreaseBindingKey", Title = "Decrease", ForeignCollectionName = nameof(GameConfiguration.WeightedAdjustments), Inline = false)]
    public virtual (string AbilityBindingKey, string IncreaseBindingKey, string DecreaseBindingKey)[] AbilityAdjustmentBindings { get; set; } = System.Array.Empty<(string AbilityBindingKey, string IncreaseBindingKey, string DecreaseBindingKey)>();

    [ConfigurationCollection(
        "Genders",
        Title = "Genders",
        Summary = "Collection of gender configurations.",
        EntityNounTitle = "Gender")]
    public virtual GenderGameConfiguration[]? Genders { get; set; } = null;

    [ConfigurationCollection(
        "PhysicalAttributeSets",
        Title = "Physical Attribute Sets",
        Summary = "Collection of physical attribute set configurations.",
        EntityNounTitle = "Physical Attribute Set")]
    public virtual PhysicalAttributeSetGameConfiguration[]? PhysicalAttributeSets { get; set; } = null;

    [ConfigurationCollection(
        "Realms",
        Title = "Realms",
        Summary = "Collection of realm configurations.",
        EntityNounTitle = "Realm")]
    public virtual RealmGameConfiguration[]? Realms { get; set; } = null;

    [ConfigurationCollection(
        "RealmCharacterClasses",
        Title = "Realm Character Classes",
        Summary = "Collection of realm character class configurations.",
        EntityNounTitle = "Realm Character Class")]
    public virtual RealmCharacterClassGameConfiguration[]? RealmCharacterClasses { get; set; } = null;

    [ConfigurationCollection(
        "Views",
        Title = "Views",
        Summary = "Collection of view configurations.",
        EntityNounTitle = "View")]
    public virtual ViewGameConfiguration[]? Views { get; set; } = null;

    [ConfigurationCollection(
        "SummonScripts",
        Title = "Summon Scripts",
        Summary = "Collection of summon script configurations.",
        EntityNounTitle = "Summon Script")]
    public virtual SummonScriptGameConfiguration[]? SummonScripts { get; set; } = null;

    [ConfigurationCollection(
        "MappedSpellScripts",
        Title = "Mapped Spell Scripts",
        Summary = "Collection of mapped-spell script configurations.",
        EntityNounTitle = "Mapped Spell Script")]
    public virtual MappedSpellScriptGameConfiguration[]? MappedSpellScripts { get; set; } = null;

    [ConfigurationCollection(
        "SummonWeightedRandoms",
        Title = "Summon Weighted Randoms",
        Summary = "Collection of summon-weighted-random configurations.",
        EntityNounTitle = "Summon Weighted Random")]
    public virtual SummonWeightedRandomGameConfiguration[]? SummonWeightedRandoms { get; set; } = null;

    [ConfigurationCollection(
        "ItemFactoryWeightedRandoms",
        Title = "Item Factory Weighted Randoms",
        Summary = "Collection of item-factory weighted-random configurations.",
        EntityNounTitle = "Item Factory Weighted Random")]
    public virtual ItemFactoryWeightedRandomGameConfiguration[]? ItemFactoryWeightedRandoms { get; set; } = null;

    [ConfigurationCollection(
        "TimerScripts",
        Title = "Timer Scripts",
        Summary = "Collection of timer script configurations.",
        EntityNounTitle = "Timer Script")]
    public virtual TimerScriptGameConfiguration[]? TimerScripts { get; set; } = null;

    [ConfigurationCollection(
        "RenderMessageScripts",
        Title = "Render Message Scripts",
        Summary = "Collection of render-message script configurations.",
        EntityNounTitle = "Render Message Script")]
    public virtual RenderMessageScriptGameConfiguration[]? RenderMessageScripts { get; set; } = null;

    [ConfigurationCollection(
       "MartialArtsAttacks",
        Title = "Martial Arts Attacks",
        Summary = "Collection of martial-arts attack configurations.",
        EntityNounTitle = "Martial Arts Attack")]
    public virtual MartialArtsAttackGameConfiguration[]? MartialArtsAttacks { get; set; } = null;

    [ConfigurationCollection(
        "AbilityScoreScripts",
        Title = "Ability Score Scripts",
        Summary = "Collection of ability-score script configurations.",
        EntityNounTitle = "Ability Score Script")]
    public virtual AbilityScoreScriptGameConfiguration[]? AbilityScoreScripts { get; set; } = null;

    [ConfigurationCollection(
        "ChestTrapCombinations",
        Title = "Chest Trap Combinations",
        Summary = "Collection of chest-trap combination configurations.",
        EntityNounTitle = "Chest Trap Combination")]
    public virtual ChestTrapCombinationGameConfiguration[]? ChestTrapCombinations { get; set; } = null;

    [ConfigurationCollection(
        "Patrons",
        Title = "Patrons",
        Summary = "Collection of patron configurations.",
        EntityNounTitle = "Patron",
        EntityNamePropertyName = "LongName")]
    public virtual PatronGameConfiguration[]? Patrons { get; set; } = null;

    [ConfigurationCollection(
        "RacialPowerTests",
        Title = "Racial Power Tests",
        Summary = "Collection of racial-power test configurations.",
        EntityNounTitle = "Racial Power Test")]
    public virtual RacialPowerTestGameConfiguration[]? RacialPowerTests { get; set; } = null;

    [ConfigurationCollection(
        "RaceAbilities",
        Title = "Race Abilities",
        Summary = "Collection of race-ability configurations.",
        EntityNounTitle = "Race Ability")]
    public virtual RaceAbilityGameConfiguration[]? RaceAbilities { get; set; } = null;

    [ConfigurationCollection(
        "RacialPowers",
        Title = "Racial Powers",
        Summary = "Collection of racial-power configurations.",
        EntityNounTitle = "Racial Power")]
    public virtual RacePowerGameConfiguration[]? RacialPowers { get; set; } = null;

    [ConfigurationCollection(
        "ConditionalScripts",
        Title = "Conditional Scripts",
        Summary = "Collection of conditional script configurations.",
        EntityNounTitle = "Conditional Script")]
    public virtual ConditionalScriptGameConfiguration[]? ConditionalScripts { get; set; } = null;

    [ConfigurationCollection(
        "CharacterClassAbilities",
        Title = "Character Class Abilities",
        Summary = "Collection of character-class ability configurations.",
        EntityNounTitle = "Character Class Ability")]
    public virtual CharacterClassAbilityGameConfiguration[]? CharacterClassAbilities { get; set; } = null;

    [ConfigurationCollection(
        "CharacterClassAndRaceInnateTotals",
        Title = "Character Class And Race Innate Totals",
        Summary = "Collection of innate-total configurations for character classes and races.",
        EntityNounTitle = "Character Class And Race Innate Total")]
    public virtual InnateTotalsGameConfiguration[]? CharacterClassAndRaceInnateTotals { get; set; } = null;

    [ConfigurationCollection(
        "Activations",
        Title = "Activations",
        Summary = "Collection of activation configurations.",
        EntityNounTitle = "Activation")]
    public virtual ActivationGameConfiguration[]? Activations { get; set; } = null;

    [ConfigurationCollection(
        "ItemFilters",
        Title = "Item Filters",
        Summary = "Collection of item filter configurations.",
        EntityNounTitle = "Item Filter")]
    public virtual ItemFilterGameConfiguration[]? ItemFilters { get; set; } = null;

    [ConfigurationCollection(
        "ProductOfSumsBoolFunctions",
        Title = "Product Of Sums Bool Functions",
        Summary = "Collection of conditional (product-of-sums) boolean function configurations.",
        EntityNounTitle = "Conditional")]
    public virtual ConditionalGameConfiguration[]? ProductOfSumsBoolFunctions { get; set; } = null;

    [ConfigurationCollection(
        "RechargeItemScripts",
        Title = "Recharge Item Scripts",
        Summary = "Collection of recharge-item script configurations.",
        EntityNounTitle = "Recharge Item Script")]
    public virtual RechargeItemScriptGameConfiguration[]? RechargeItemScripts { get; set; } = null;

    [ConfigurationCollection(
        "Talents",
        Title = "Talents",
        Summary = "Collection of talent configurations.",
        EntityNounTitle = "Talent")]
    public virtual TalentGameConfiguration[]? Talents { get; set; } = null;

    [ConfigurationCollection(
        "TeleportSelfScripts",
        Title = "Teleport Self Scripts",
        Summary = "Collection of teleport-self script configurations.",
        EntityNounTitle = "Teleport Self Script")]
    public virtual TeleportSelfScriptGameConfiguration[]? TeleportSelfScripts { get; set; } = null;

    [ConfigurationCollection(
        "MappedItemEnhancements",
        Title = "Mapped Item Enhancements",
        Summary = "Collection of mapped-item enhancement configurations.",
        EntityNounTitle = "Mapped Item Enhancement")]
    public virtual MappedItemEnhancementGameConfiguration[]? MappedItemEnhancements { get; set; } = null;

    [ConfigurationCollection(
        "ConsumeScripts",
        Title = "Consume Scripts",
        Summary = "Configurations that control food consumption behavior.",
        EntityNounTitle = "Consume Script")]
    public virtual SustenanceScriptGameConfiguration[]? SustenanceScripts { get; set; } = null;

    [ConfigurationCollection(
        "ChestTraps",
        Title = "Chest Traps",
        Summary = "Collection of chest-trap configurations.",
        EntityNounTitle = "Chest Trap")]
    public virtual ChestTrapGameConfiguration[]? ChestTraps { get; set; } = null;

    [ConfigurationProperty("string[]?",
        Title = "Game Tick Event Binding Keys",
        Description = "Binding keys for events that occur on each game tick.")]
    public virtual string[]? GameTickEventBindingKeys { get; set; } = null;

    [ConfigurationProperty("int",
        Title = "Max Monster Count",
        Description = "Maximum number of monsters allowed.")]
    public virtual int MaxMonsterCount { get; set; } = 512;

    [ConfigurationProperty("int",
           Title = "To-Hit Bonus Multiplier",
           Description = "The multiplier applied to the character's bonus to-hit.")]
    public virtual int ToHitBonusMultipler { get; set; } = 3;

    [ConfigurationProperty("int",
        Title = "Compact Monster Cut In",
        Description = "Number of monsters at which compacting begins.")]
    public virtual int CompactMonsterCutIn { get; set; } = 32;

    [ConfigurationProperty("int",
        Title = "Compact Monster Cut Out Target",
        Description = "Target number of monsters to reduce to when compacting.")]
    public virtual int CompactMonsterCutOutTarget { get; set; } = 64;

    [ConfigurationProperty("int",
        Title = "Throwing Minimum Hit Chance Percentage",
        Description = "When throwing, always ensure a chance to hit.  Use zero to remove this chance.",
        DefaultValue = new string[] { "5" })]
    public int RangedAttackMinimumHitChancePercentage { get; } = 5;

    [ConfigurationProperty("int",
        Title = "Throwing Maximum Miss Chance Percentage",
        Description = "When throwing, always ensure a chance to miss.  Use zero to remove this chance.",
        DefaultValue = new string[] { "5" })]
    public int ThrowingMaximumMissChancePercentage { get; } = 5;

    [ConfigurationProperty("int",
        Title = "Throwing Invisible Monster Hit Chance Percentage",
        Description = "Determines the percentage of the normal distance-based hit chance retained when throwing at an invisible monster. A value of 50 reduces the hit chance by half, while 100 applies no penalty and 0 eliminates the normal hit chance.",
        DefaultValue = new string[] { "75" })]
    public int RangedAttackInvisibleMonsterHitChancePercentage { get; } = 75;

    [ConfigurationProperty("int", 
        Title = "Monster Armor Class Percentage", 
        Description = "Determines the percentage of a monster's armor class used when calculating whether a thrown attack hits. A value of 75 uses three-quarters of the monster's armor class, while 100 uses its full armor class and 0 ignores armor class.", 
        DefaultValue = new string[] { "75" })]
    public int RangedAttackMonsterArmorClassPiercingPercentage { get; } = 75;

    [ConfigurationProperty("int",
        Title = "Minimum Perception Percentage",
        Description = "The minimum perception percentage.",
        DefaultValue = new string[] { "2" })]
    public virtual int MinimumPerceptionPercentage { get; set; } = 2;

    [ConfigurationProperty("int?",
        Title = "Max Message Log Length",
        Description = "Number of log items that the message history may store. Null indicates no limit.")]
    public virtual int? MaxMessageLogLength { get; set; } = 2048;

    [ConfigurationProperty("int",
        Title = "Follow Distance",
        Description = "Distance at which followers remain from the player.")]
    public virtual int FollowDistance { get; set; } = 4;

    [ConfigurationProperty("int",
        Title = "Decay Rate",
        Description = "Rate at which certain game elements decay.")]
    public virtual int DecayRate { get; set; } = 10;

    [ConfigurationProperty("int",
        Title = "Patron Resting Favour",
        Description = "Favour amount awarded when resting with a patron.")]
    public virtual int PatronRestingFavour { get; set; } = 30;

    [ConfigurationProperty("string?",
        Title = "Dungeon View Binding Key",
        Description = "Binding key for the dungeon view.")]
    public virtual string? DungeonViewBindingKey { get; set; } = null;

    [ConfigurationProperty("string?",
        Title = "Startup Town Name",
        Description = "Name of the town where the player will start, or null to choose a random startup town from available towns.")]
    public virtual string? StartupTownName { get; set; } = null;

    [ConfigurationProperty("string[]?",
        Title = "Gold Factories Binding Keys",
        Description = "Binding keys for gold factories.")]
    public virtual string[]? GoldFactoriesBindingKeys { get; set; } = null;

    [ConfigurationProperty("string",
        Title = "Gold Item Is Great Probability Expression",
        Description = "Probability expression that determines whether a gold-containing item is considered 'great'.")]
    public virtual string? GoldItemIsGreatProbabilityExpression { get; set; } = "0.05"; // 1 in 20 or 5%

    [ConfigurationProperty("string[]?",
        Title = "Shopkeeper Accepted Comments",
        Description = "Accepted shopkeeper comment strings.")]
    public virtual string[]? ShopkeeperAcceptedComments { get; set; } = null;

    [ConfigurationProperty("string[]?",
        Title = "Illegible Flavor Syllables",
        Description = "Syllables used to represent illegible flavors.")]
    public virtual string[]? IllegibleFlavorSyllables { get; set; } = null;

    [ConfigurationProperty("string[]?",
        Title = "Find Quests",
        Description = "Find-quest strings.")]
    public virtual string[]? FindQuests { get; set; } = null;

    [ConfigurationProperty("string[]?",
        Title = "Elvish Texts",
        Description = "Elvish text strings.")]
    public virtual string[]? ElvishTexts { get; set; } = null;

    [ConfigurationProperty("string[]?",
        Title = "Funny Descriptions",
        Description = "Funny description strings.")]
    public virtual string[]? FunnyDescriptions { get; set; } = null;

    [ConfigurationProperty("string[]?",
        Title = "Funny Comments",
        Description = "Funny comment strings.")]
    public virtual string[]? FunnyComments { get; set; } = null;

    [ConfigurationProperty("string[]?",
        Title = "Horrific Descriptions",
        Description = "Horrific description strings.")]
    public virtual string[]? HorrificDescriptions { get; set; } = null;

    [ConfigurationProperty("int[]",
        Title = "Required Experience Per Level",
        Description = "Array of required experience values for each level.")]
    public virtual int[] RequiredExperiencePerLevel { get; set; } = new int[] // TODO: Need defaults removed.
    {
        10, 25, 45, 70, 100, 140, 200, 280, 380, 500, 650, 850, 1100, 1400, 1800, 2300, 2900, 3600, 4400, 5400,
        6800, 8400, 10200, 12500, 17500, 25000, 35000, 50000, 75000, 100000, 150000, 200000, 275000, 350000, 450000,
        550000, 700000, 850000, 1000000, 1250000, 1500000, 1800000, 2100000, 2400000, 2700000, 3000000, 3500000,
        4000000, 4500000, 5000000
    };

    [ConfigurationProperty("double",
        Title = "Sunrise And Sunset Latitude",
        Description = "The latitude that is used to determine the time for sunrise and sunset.")]
    public virtual double SunriseAndSunsetLatitude { get; set; } = 50.838;

    [ConfigurationProperty("int[]",
        Title = "Extract Energy",
        Description = "Energy extracted per speed class.")]
    public virtual int[] ExtractEnergy { get; set; } = new int[] // TODO: Need defaults removed.
    {
	/* Slow 0-9 */       1,  1,  1,  1,  1,  1,  1,  1,  1,  1,
	/* Slow 10-19 */     1,  1,  1,  1,  1,  1,  1,  1,  1,  1,
	/* Slow 20-29 */     1,  1,  1,  1,  1,  1,  1,  1,  1,  1,
	/* Slow 30-49 */     1,  1,  1,  1,  1,  1,  1,  1,  1,  1,
	/* Slow 40-59 */     1,  1,  1,  1,  1,  1,  1,  1,  1,  1,
	/* Slow 50-69 */     1,  1,  1,  1,  1,  1,  1,  1,  1,  1,
	/* S-50 60-79 */     1,  1,  1,  1,  1,  1,  1,  1,  1,  1,
	/* S-40 70-89 */     2,  2,  2,  2,  2,  2,  2,  2,  2,  2,
	/* S-30 80-89 */     2,  2,  2,  2,  2,  2,  2,  3,  3,  3,
	/* S-20 90-99 */     3,  3,  3,  3,  3,  4,  4,  4,  4,  4,
	/* S-10 100-109 */   5,  5,  5,  5,  6,  6,  7,  7,  8,  9,
	/* Norm 110-129 */  10, 11, 12, 13, 14, 15, 16, 17, 18, 19,
	/* F+10 120-139 */  20, 21, 22, 23, 24, 25, 26, 27, 28, 29,
	/* F+20 130-139 */  30, 31, 32, 33, 34, 35, 36, 36, 37, 37,
	/* F+30 140-149 */  38, 38, 39, 39, 40, 40, 40, 41, 41, 41,
	/* F+40 150-159 */  42, 42, 42, 43, 43, 43, 44, 44, 44, 44,
	/* F+50 160-169 */  45, 45, 45, 45, 45, 46, 46, 46, 46, 46,
	/* F+60 170-179 */  47, 47, 47, 47, 47, 48, 48, 48, 48, 48,
	/* F+70 180-189 */  49, 49, 49, 49, 49, 49, 49, 49, 49, 49,
	/* Fast 190-199 */  49, 49, 49, 49, 49, 49, 49, 49, 49, 49
    };

    [ConfigurationProperty("int",
        Title = "Minimum Ability Score",
        Description = "Lowest effective and innate score, in tenths of a point.")]
    public virtual int MinimumAbilityScore { get; set; } = 30;

    [ConfigurationProperty("int",
        Title = "Maximum Innate Ability Score",
        Description = "Upper bound for natural advancement, in tenths of a point.  This value prevents permanent increases reaching 18/220 without equipment unless the gamepack independently restricts those increases.")]
    public virtual int MaximumInnateAbilityScore { get; set; } = 280;

    [ConfigurationProperty("int",
        Title = "Maximum Ability Score",
        Description = "Highest calculated score in tenths of a point. Contributions retain their full values.")]
    public virtual int MaximumAbilityScore { get; set; } = 400;

    [ConfigurationProperty("int[][]",
        Title = "Ability Check Power Ranges",
        Description = "Each row gives the inclusive minimum linear score and the die size for ability checks. The CHA expression uses the same power rating. The first and last rows also cover scores outside the listed minima.")]
    public virtual int[][] AbilityCheckPowerRanges { get; set; } = new int[][]
    {
        new[] { 0, 0 },
        new[] { 1, 1 },
        new[] { 11, 2 },
        new[] { 21, 3 },
        new[] { 31, 4 },
        new[] { 41, 5 },
        new[] { 51, 6 },
        new[] { 61, 7 },
        new[] { 71, 8 },
        new[] { 81, 9 },
        new[] { 91, 10 },
        new[] { 101, 11 },
        new[] { 111, 12 },
        new[] { 121, 13 },
        new[] { 131, 14 },
        new[] { 141, 15 },
        new[] { 151, 16 },
        new[] { 161, 17 },
        new[] { 171, 18 },
        new[] { 181, 19 },
        new[] { 182, 20 },
        new[] { 183, 21 },
        new[] { 184, 22 },
        new[] { 185, 23 },
        new[] { 186, 24 },
        new[] { 187, 25 },
        new[] { 188, 26 },
        new[] { 189, 27 },
        new[] { 190, 28 },
        new[] { 191, 29 },
        new[] { 192, 30 },
        new[] { 193, 31 },
        new[] { 194, 32 },
        new[] { 195, 33 },
        new[] { 196, 34 },
        new[] { 197, 35 },
        new[] { 198, 36 },
        new[] { 199, 37 },
        new[] { 200, 38 },
        new[] { 201, 39 },
        new[] { 202, 40 },
        new[] { 203, 41 },
        new[] { 204, 42 },
        new[] { 205, 43 },
        new[] { 206, 44 },
        new[] { 207, 45 },
        new[] { 208, 46 },
        new[] { 209, 47 },
        new[] { 210, 48 },
        new[] { 211, 49 },
        new[] { 212, 50 },
        new[] { 213, 51 },
        new[] { 214, 52 },
        new[] { 215, 53 },
        new[] { 216, 54 },
        new[] { 217, 55 },
        new[] { 218, 56 },
        new[] { 219, 57 },
        new[] { 220, 58 },
        new[] { 221, 59 },
        new[] { 222, 60 },
        new[] { 223, 61 },
        new[] { 224, 62 },
        new[] { 225, 63 },
        new[] { 226, 64 },
        new[] { 227, 65 },
        new[] { 228, 66 },
        new[] { 229, 67 },
        new[] { 230, 68 },
        new[] { 231, 69 },
        new[] { 232, 70 },
        new[] { 233, 71 },
        new[] { 234, 72 },
        new[] { 235, 73 },
        new[] { 236, 74 },
        new[] { 237, 75 },
        new[] { 238, 76 },
        new[] { 239, 77 },
        new[] { 240, 78 },
        new[] { 241, 79 },
        new[] { 242, 80 },
        new[] { 243, 81 },
        new[] { 244, 82 },
        new[] { 245, 83 },
        new[] { 246, 84 },
        new[] { 247, 85 },
        new[] { 248, 86 },
        new[] { 249, 87 },
        new[] { 250, 88 },
        new[] { 251, 89 },
        new[] { 252, 90 },
        new[] { 253, 91 },
        new[] { 254, 92 },
        new[] { 255, 93 },
        new[] { 256, 94 },
        new[] { 257, 95 },
        new[] { 258, 96 },
        new[] { 259, 97 },
        new[] { 260, 98 },
        new[] { 261, 99 },
        new[] { 262, 100 },
        new[] { 263, 101 },
        new[] { 264, 102 },
        new[] { 265, 103 },
        new[] { 266, 104 },
        new[] { 267, 105 },
        new[] { 268, 106 },
        new[] { 269, 107 },
        new[] { 270, 108 },
        new[] { 271, 109 },
        new[] { 272, 110 },
        new[] { 273, 111 },
        new[] { 274, 112 },
        new[] { 275, 113 },
        new[] { 276, 114 },
        new[] { 277, 115 },
        new[] { 278, 116 },
        new[] { 279, 117 },
        new[] { 280, 118 },
        new[] { 281, 119 },
        new[] { 282, 120 },
        new[] { 283, 121 },
        new[] { 284, 122 },
        new[] { 285, 123 },
        new[] { 286, 124 },
        new[] { 287, 125 },
        new[] { 288, 126 },
        new[] { 289, 127 },
        new[] { 290, 128 },
        new[] { 291, 129 },
        new[] { 292, 130 },
        new[] { 293, 131 },
        new[] { 294, 132 },
        new[] { 295, 133 },
        new[] { 296, 134 },
        new[] { 297, 135 },
        new[] { 298, 136 },
        new[] { 299, 137 },
        new[] { 300, 138 },
        new[] { 301, 139 },
        new[] { 302, 140 },
        new[] { 303, 141 },
        new[] { 304, 142 },
        new[] { 305, 143 },
        new[] { 306, 144 },
        new[] { 307, 145 },
        new[] { 308, 146 },
        new[] { 309, 147 },
        new[] { 310, 148 },
        new[] { 311, 149 },
        new[] { 312, 150 },
        new[] { 313, 151 },
        new[] { 314, 152 },
        new[] { 315, 153 },
        new[] { 316, 154 },
        new[] { 317, 155 },
        new[] { 318, 156 },
        new[] { 319, 157 },
        new[] { 320, 158 },
        new[] { 321, 159 },
        new[] { 322, 160 },
        new[] { 323, 161 },
        new[] { 324, 162 },
        new[] { 325, 163 },
        new[] { 326, 164 },
        new[] { 327, 165 },
        new[] { 328, 166 },
        new[] { 329, 167 },
        new[] { 330, 168 },
        new[] { 331, 169 },
        new[] { 332, 170 },
        new[] { 333, 171 },
        new[] { 334, 172 },
        new[] { 335, 173 },
        new[] { 336, 174 },
        new[] { 337, 175 },
        new[] { 338, 176 },
        new[] { 339, 177 },
        new[] { 340, 178 },
        new[] { 341, 179 },
        new[] { 342, 180 },
        new[] { 343, 181 },
        new[] { 344, 182 },
        new[] { 345, 183 },
        new[] { 346, 184 },
        new[] { 347, 185 },
        new[] { 348, 186 },
        new[] { 349, 187 },
        new[] { 350, 188 },
        new[] { 351, 189 },
        new[] { 352, 190 },
        new[] { 353, 191 },
        new[] { 354, 192 },
        new[] { 355, 193 },
        new[] { 356, 194 },
        new[] { 357, 195 },
        new[] { 358, 196 },
        new[] { 359, 197 },
        new[] { 360, 198 },
        new[] { 361, 199 },
        new[] { 362, 200 },
        new[] { 363, 201 },
        new[] { 364, 202 },
        new[] { 365, 203 },
        new[] { 366, 204 },
        new[] { 367, 205 },
        new[] { 368, 206 },
        new[] { 369, 207 },
        new[] { 370, 208 },
        new[] { 371, 209 },
        new[] { 372, 210 },
        new[] { 373, 211 },
        new[] { 374, 212 },
        new[] { 375, 213 },
        new[] { 376, 214 },
        new[] { 377, 215 },
        new[] { 378, 216 },
        new[] { 379, 217 },
        new[] { 380, 218 },
        new[] { 381, 219 },
        new[] { 382, 220 },
        new[] { 383, 221 },
        new[] { 384, 222 },
        new[] { 385, 223 },
        new[] { 386, 224 },
        new[] { 387, 225 },
        new[] { 388, 226 },
        new[] { 389, 227 },
        new[] { 390, 228 },
        new[] { 391, 229 },
        new[] { 392, 230 },
        new[] { 393, 231 },
        new[] { 394, 232 },
        new[] { 395, 233 },
        new[] { 396, 234 },
        new[] { 397, 235 },
        new[] { 398, 236 },
        new[] { 399, 237 },
        new[] { 400, 238 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Charisma Price Adjustment Ranges",
        Description = "Each row gives the inclusive linear score minimum and the price adjustment for charisma (as a percentage of normal price). Scores below the first value are inclusive.  The last score is inclusive.")]
    public virtual int[][] CharismaPriceAdjustmentRanges { get; set; } = new int[][]
    {
        new[] { 30, 130 },
        new[] { 31, 125 },
        new[] { 41, 122 },
        new[] { 51, 120 },
        new[] { 61, 118 },
        new[] { 71, 116 },
        new[] { 81, 114 },
        new[] { 91, 112 },
        new[] { 101, 110 },
        new[] { 111, 108 },
        new[] { 121, 106 },
        new[] { 131, 104 },
        new[] { 141, 103 },
        new[] { 151, 102 },
        new[] { 161, 101 },
        new[] { 171, 100 },
        new[] { 190, 99 },
        new[] { 200, 98 },
        new[] { 210, 97 },
        new[] { 220, 96 },
        new[] { 230, 95 },
        new[] { 240, 94 },
        new[] { 250, 93 },
        new[] { 260, 92 },
        new[] { 270, 91 },
        new[] { 280, 90 },
        new[] { 290, 89 },
        new[] { 300, 88 },
        new[] { 310, 87 },
        new[] { 320, 86 },
        new[] { 330, 85 },
        new[] { 340, 84 },
        new[] { 350, 83 },
        new[] { 360, 82 },
        new[] { 370, 81 },
        new[] { 380, 80 },
        new[] { 390, 79 },
        new[] { 400, 78 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Con Health Bonus Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Constitution adjustment to maximum hit points, in half hit points per character level. Multiply the value by the level and divide by two, rounding toward zero. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] ConHealthBonusRanges { get; set; } = new int[][]
    {
        new[] { 30, -5 },
        new[] { 31, -3 },
        new[] { 41, -2 },
        new[] { 51, -1 },
        new[] { 61, 0 },
        new[] { 141, 1 },
        new[] { 161, 2 },
        new[] { 171, 3 },
        new[] { 190, 4 },
        new[] { 230, 5 },
        new[] { 240, 6 },
        new[] { 250, 7 },
        new[] { 260, 8 },
        new[] { 270, 9 },
        new[] { 280, 10 },
        new[] { 290, 11 },
        new[] { 300, 12 },
        new[] { 310, 13 },
        new[] { 320, 14 },
        new[] { 330, 15 },
        new[] { 340, 16 },
        new[] { 350, 18 },
        new[] { 360, 20 },
        new[] { 370, 22 },
        new[] { 380, 25 },
        new[] { 390, 26 },
        new[] { 400, 27 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Con Recovery Speed Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Constitution bonus to recovery from poisoning, stunning and bleeding. Each recovery tick removes one plus this value from each affected timer. Mortal wounds do not heal this way. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] ConRecoverySpeedRanges { get; set; } = new int[][]
    {
        new[] { 30, 0 },
        new[] { 131, 1 },
        new[] { 171, 2 },
        new[] { 230, 3 },
        new[] { 280, 4 },
        new[] { 300, 5 },
        new[] { 310, 6 },
        new[] { 330, 7 },
        new[] { 350, 8 },
        new[] { 380, 9 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Dex Armor Class Bonus Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Dexterity bonus or penalty added directly to armor class. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] DexArmorClassBonusRanges { get; set; } = new int[][]
    {
        new[] { 30, -4 },
        new[] { 31, -3 },
        new[] { 41, -2 },
        new[] { 51, -1 },
        new[] { 61, 0 },
        new[] { 141, 1 },
        new[] { 171, 2 },
        new[] { 230, 3 },
        new[] { 260, 4 },
        new[] { 270, 5 },
        new[] { 280, 6 },
        new[] { 290, 7 },
        new[] { 300, 8 },
        new[] { 310, 9 },
        new[] { 330, 10 },
        new[] { 340, 11 },
        new[] { 350, 12 },
        new[] { 360, 13 },
        new[] { 370, 14 },
        new[] { 380, 15 },
        new[] { 400, 16 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Dex Attack Bonus Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Dexterity bonus or penalty to hit. It combines with the Strength bonus to hit. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] DexAttackBonusRanges { get; set; } = new int[][]
    {
        new[] { 30, -3 },
        new[] { 31, -2 },
        new[] { 51, -1 },
        new[] { 71, 0 },
        new[] { 151, 1 },
        new[] { 161, 2 },
        new[] { 171, 3 },
        new[] { 230, 4 },
        new[] { 270, 5 },
        new[] { 280, 6 },
        new[] { 290, 7 },
        new[] { 300, 8 },
        new[] { 310, 9 },
        new[] { 330, 10 },
        new[] { 340, 11 },
        new[] { 350, 12 },
        new[] { 360, 13 },
        new[] { 370, 14 },
        new[] { 380, 15 },
        new[] { 400, 16 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Dex Attack Speed Component Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Dexterity column in the melee attacks per round table. Values above 11 use column 11. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] DexAttackSpeedComponentRanges { get; set; } = new int[][]
    {
        new[] { 30, 0 },
        new[] { 91, 1 },
        new[] { 190, 2 },
        new[] { 230, 3 },
        new[] { 250, 4 },
        new[] { 270, 5 },
        new[] { 280, 6 },
        new[] { 290, 7 },
        new[] { 300, 8 },
        new[] { 310, 9 },
        new[] { 320, 10 },
        new[] { 330, 11 },
        new[] { 340, 12 },
        new[] { 350, 14 },
        new[] { 360, 16 },
        new[] { 370, 18 },
        new[] { 380, 20 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Dex Disarm Bonus Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Dexterity bonus added to the trap disarming skill alongside the Intelligence bonus. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] DexDisarmBonusRanges { get; set; } = new int[][]
    {
        new[] { 30, 0 },
        new[] { 121, 1 },
        new[] { 151, 2 },
        new[] { 171, 4 },
        new[] { 220, 5 },
        new[] { 250, 6 },
        new[] { 270, 7 },
        new[] { 280, 8 },
        new[] { 330, 9 },
        new[] { 380, 10 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Dex Theft Avoidance Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Dexterity contribution to the chance of preventing theft, in percentage points. Add the character level to get the chance unless paralyzed. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] DexTheftAvoidanceRanges { get; set; } = new int[][]
    {
        new[] { 30, 0 },
        new[] { 31, 1 },
        new[] { 41, 2 },
        new[] { 51, 3 },
        new[] { 61, 4 },
        new[] { 71, 5 },
        new[] { 91, 6 },
        new[] { 111, 7 },
        new[] { 131, 8 },
        new[] { 151, 9 },
        new[] { 171, 10 },
        new[] { 200, 15 },
        new[] { 220, 20 },
        new[] { 230, 25 },
        new[] { 240, 30 },
        new[] { 250, 35 },
        new[] { 260, 40 },
        new[] { 270, 45 },
        new[] { 280, 50 },
        new[] { 290, 60 },
        new[] { 300, 70 },
        new[] { 310, 80 },
        new[] { 320, 90 },
        new[] { 330, 100 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Half Spells Per Level Ranges",
        Description = "Each row gives the inclusive linear score minimum and the number of half-spells allowed per spellcasting level. Multiply the value by the number of spellcasting levels and divide by two, dropping any fraction. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] HalfSpellsPerLevelRanges { get; set; } = new int[][]
    {
        new[] { 30, 0 },
        new[] { 71, 1 },
        new[] { 111, 2 },
        new[] { 230, 3 },
        new[] { 270, 4 },
        new[] { 300, 5 },
        new[] { 390, 6 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Int Disarm Bonus Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Intelligence bonus added to the trap disarming skill alongside the Dexterity bonus. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] IntDisarmBonusRanges { get; set; } = new int[][]
    {
        new[] { 30, 0 },
        new[] { 71, 1 },
        new[] { 141, 2 },
        new[] { 171, 3 },
        new[] { 210, 4 },
        new[] { 230, 5 },
        new[] { 240, 6 },
        new[] { 250, 7 },
        new[] { 260, 8 },
        new[] { 270, 9 },
        new[] { 280, 10 },
        new[] { 300, 11 },
        new[] { 310, 12 },
        new[] { 320, 13 },
        new[] { 330, 14 },
        new[] { 340, 15 },
        new[] { 350, 16 },
        new[] { 360, 17 },
        new[] { 370, 18 },
        new[] { 380, 19 },
        new[] { 400, 20 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Int Use Device Bonus Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Intelligence bonus added to the skill used to activate magic devices. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] IntUseDeviceBonusRanges { get; set; } = new int[][]
    {
        new[] { 30, 0 },
        new[] { 71, 1 },
        new[] { 141, 2 },
        new[] { 171, 3 },
        new[] { 200, 4 },
        new[] { 220, 5 },
        new[] { 240, 6 },
        new[] { 260, 7 },
        new[] { 280, 8 },
        new[] { 290, 9 },
        new[] { 300, 10 },
        new[] { 310, 11 },
        new[] { 320, 12 },
        new[] { 330, 13 },
        new[] { 340, 14 },
        new[] { 350, 15 },
        new[] { 360, 16 },
        new[] { 370, 17 },
        new[] { 380, 18 },
        new[] { 390, 19 },
        new[] { 400, 20 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Mana Bonus Ranges",
        Description = "Each row gives the inclusive linear score minimum and the mana allowance in half mana points per spellcasting level. Multiply the value by the number of spellcasting levels and divide by two, dropping any fraction. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] ManaBonusRanges { get; set; } = new int[][]
    {
        new[] { 30, 0 },
        new[] { 71, 1 },
        new[] { 81, 2 },
        new[] { 171, 3 },
        new[] { 230, 4 },
        new[] { 250, 5 },
        new[] { 260, 6 },
        new[] { 270, 7 },
        new[] { 280, 8 },
        new[] { 290, 9 },
        new[] { 300, 10 },
        new[] { 310, 11 },
        new[] { 320, 12 },
        new[] { 330, 13 },
        new[] { 340, 14 },
        new[] { 350, 15 },
        new[] { 360, 16 },
        new[] { 380, 17 },
        new[] { 400, 18 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Spell Failure Reduction Ranges",
        Description = "Each row gives the inclusive linear score minimum and the factor used to reduce spell failure. A value of 1 leaves the chance unchanged. Each point above 1 lowers it by 3 percentage points, and 0 raises it by 3. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] SpellFailureReductionRanges { get; set; } = new int[][]
    {
        new[] { 30, 0 },
        new[] { 71, 1 },
        new[] { 141, 2 },
        new[] { 171, 3 },
        new[] { 230, 4 },
        new[] { 250, 5 },
        new[] { 260, 6 },
        new[] { 270, 7 },
        new[] { 280, 8 },
        new[] { 290, 9 },
        new[] { 300, 10 },
        new[] { 310, 11 },
        new[] { 320, 12 },
        new[] { 330, 13 },
        new[] { 340, 14 },
        new[] { 350, 15 },
        new[] { 360, 16 },
        new[] { 370, 17 },
        new[] { 380, 18 },
        new[] { 390, 19 },
        new[] { 400, 20 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Spell Min Fail Chance Ranges",
        Description = "Each row gives the inclusive linear score minimum and the minimum spell failure chance as a percentage. A higher minimum set by the character class takes precedence. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] SpellMinFailChanceRanges { get; set; } = new int[][]
    {
        new[] { 30, 99 },
        new[] { 71, 50 },
        new[] { 81, 30 },
        new[] { 91, 20 },
        new[] { 101, 15 },
        new[] { 111, 12 },
        new[] { 121, 11 },
        new[] { 131, 10 },
        new[] { 141, 9 },
        new[] { 151, 8 },
        new[] { 161, 7 },
        new[] { 171, 6 },
        new[] { 200, 5 },
        new[] { 230, 4 },
        new[] { 270, 3 },
        new[] { 290, 2 },
        new[] { 330, 1 },
        new[] { 380, 0 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Str Attack Bonus Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Strength bonus or penalty to hit. It combines with the Dexterity bonus to hit. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] StrAttackBonusRanges { get; set; } = new int[][]
    {
        new[] { 30, -3 },
        new[] { 31, -2 },
        new[] { 41, -1 },
        new[] { 61, 0 },
        new[] { 171, 1 },
        new[] { 250, 2 },
        new[] { 260, 3 },
        new[] { 270, 4 },
        new[] { 280, 5 },
        new[] { 290, 6 },
        new[] { 300, 7 },
        new[] { 310, 8 },
        new[] { 320, 9 },
        new[] { 330, 10 },
        new[] { 340, 11 },
        new[] { 350, 12 },
        new[] { 360, 13 },
        new[] { 370, 14 },
        new[] { 380, 15 },
        new[] { 400, 16 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Str Attack Speed Component Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Strength value used to select the melee attacks per round row. Multiply it by the class attack speed multiplier, divide by the greater of the weapon weight and the class MaximumWeight setting, and cap the row at 11. This value also affects door bashing and throwing distance. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] StrAttackSpeedComponentRanges { get; set; } = new int[][]
    {
        new[] { 30, 3 },
        new[] { 31, 4 },
        new[] { 41, 5 },
        new[] { 51, 6 },
        new[] { 61, 7 },
        new[] { 71, 8 },
        new[] { 81, 9 },
        new[] { 91, 10 },
        new[] { 101, 11 },
        new[] { 111, 12 },
        new[] { 121, 13 },
        new[] { 131, 14 },
        new[] { 141, 15 },
        new[] { 151, 16 },
        new[] { 161, 17 },
        new[] { 171, 20 },
        new[] { 190, 30 },
        new[] { 200, 40 },
        new[] { 210, 50 },
        new[] { 220, 60 },
        new[] { 230, 70 },
        new[] { 240, 80 },
        new[] { 250, 90 },
        new[] { 260, 100 },
        new[] { 270, 110 },
        new[] { 280, 120 },
        new[] { 290, 130 },
        new[] { 300, 140 },
        new[] { 310, 150 },
        new[] { 320, 160 },
        new[] { 330, 170 },
        new[] { 340, 180 },
        new[] { 350, 190 },
        new[] { 360, 200 },
        new[] { 370, 210 },
        new[] { 380, 220 },
        new[] { 390, 230 },
        new[] { 400, 240 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Str Carrying Capacity Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Strength value used to calculate carrying capacity. Each unit represents five pounds of capacity. Excess weight can reduce movement speed. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] StrCarryingCapacityRanges { get; set; } = new int[][]
    {
        new[] { 30, 5 },
        new[] { 31, 6 },
        new[] { 41, 7 },
        new[] { 51, 8 },
        new[] { 61, 9 },
        new[] { 71, 10 },
        new[] { 81, 11 },
        new[] { 91, 12 },
        new[] { 101, 13 },
        new[] { 111, 14 },
        new[] { 121, 15 },
        new[] { 131, 16 },
        new[] { 141, 17 },
        new[] { 151, 18 },
        new[] { 161, 19 },
        new[] { 171, 20 },
        new[] { 190, 22 },
        new[] { 200, 24 },
        new[] { 210, 26 },
        new[] { 220, 28 },
        new[] { 230, 30 },
        new[] { 240, 31 },
        new[] { 260, 32 },
        new[] { 280, 33 },
        new[] { 300, 34 },
        new[] { 320, 35 },
        new[] { 340, 36 },
        new[] { 360, 37 },
        new[] { 380, 38 },
        new[] { 400, 39 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Str Damage Bonus Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Strength bonus or penalty to attack damage, in points. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] StrDamageBonusRanges { get; set; } = new int[][]
    {
        new[] { 30, -2 },
        new[] { 41, -1 },
        new[] { 61, 0 },
        new[] { 151, 1 },
        new[] { 161, 2 },
        new[] { 200, 3 },
        new[] { 250, 4 },
        new[] { 260, 5 },
        new[] { 280, 6 },
        new[] { 290, 7 },
        new[] { 300, 8 },
        new[] { 310, 9 },
        new[] { 320, 10 },
        new[] { 330, 11 },
        new[] { 340, 12 },
        new[] { 350, 13 },
        new[] { 360, 14 },
        new[] { 370, 15 },
        new[] { 380, 16 },
        new[] { 390, 18 },
        new[] { 400, 20 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Str Digging Bonus Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Strength bonus added to the tunneling skill used for digging. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] StrDiggingBonusRanges { get; set; } = new int[][]
    {
        new[] { 30, 0 },
        new[] { 41, 1 },
        new[] { 51, 2 },
        new[] { 61, 3 },
        new[] { 71, 4 },
        new[] { 91, 5 },
        new[] { 111, 6 },
        new[] { 131, 7 },
        new[] { 151, 8 },
        new[] { 171, 9 },
        new[] { 190, 10 },
        new[] { 200, 12 },
        new[] { 210, 15 },
        new[] { 220, 20 },
        new[] { 230, 25 },
        new[] { 240, 30 },
        new[] { 250, 35 },
        new[] { 260, 40 },
        new[] { 270, 45 },
        new[] { 280, 50 },
        new[] { 290, 55 },
        new[] { 300, 60 },
        new[] { 310, 65 },
        new[] { 320, 70 },
        new[] { 330, 75 },
        new[] { 340, 80 },
        new[] { 350, 85 },
        new[] { 360, 90 },
        new[] { 370, 95 },
        new[] { 380, 100 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Str Max Weapon Weight Ranges",
        Description = "Each row gives the inclusive linear score minimum and the maximum weapon weight in whole pounds that the character can wield without a heavy weapon penalty. The comparison drops any fractional pound from the weapon weight. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] StrMaxWeaponWeightRanges { get; set; } = new int[][]
    {
        new[] { 30, 4 },
        new[] { 31, 5 },
        new[] { 41, 6 },
        new[] { 51, 7 },
        new[] { 61, 8 },
        new[] { 71, 10 },
        new[] { 81, 12 },
        new[] { 91, 14 },
        new[] { 101, 16 },
        new[] { 111, 18 },
        new[] { 121, 20 },
        new[] { 131, 22 },
        new[] { 141, 24 },
        new[] { 151, 26 },
        new[] { 161, 28 },
        new[] { 171, 30 },
        new[] { 200, 35 },
        new[] { 210, 40 },
        new[] { 220, 45 },
        new[] { 230, 50 },
        new[] { 240, 55 },
        new[] { 250, 60 },
        new[] { 260, 65 },
        new[] { 270, 70 },
        new[] { 280, 80 },
        new[] { 330, 90 },
        new[] { 380, 100 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Wis Saving Throw Bonus Ranges",
        Description = "Each row gives the inclusive linear score minimum and the Wisdom bonus added to the saving throw skill used to resist hostile effects. Scores below the first minimum use the first row. Scores at or above the last minimum use the last row.")]
    public virtual int[][] WisSavingThrowBonusRanges { get; set; } = new int[][]
    {
        new[] { 30, 0 },
        new[] { 71, 1 },
        new[] { 141, 2 },
        new[] { 171, 3 },
        new[] { 230, 4 },
        new[] { 250, 5 },
        new[] { 270, 6 },
        new[] { 280, 7 },
        new[] { 290, 8 },
        new[] { 300, 9 },
        new[] { 310, 10 },
        new[] { 320, 11 },
        new[] { 330, 12 },
        new[] { 340, 13 },
        new[] { 350, 14 },
        new[] { 360, 15 },
        new[] { 370, 16 },
        new[] { 380, 17 },
        new[] { 390, 18 },
        new[] { 400, 19 },
    };

    [ConfigurationProperty("int[][]",
        Title = "Blows Table",
        Description = "Table describing number of blows by attack/speed group.")]
    public virtual int[][] BlowsTable { get; set; } = new int[][]
    {
        new[] {1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 3},
        new[] {1, 1, 1, 1, 2, 2, 3, 3, 3, 4, 4, 4},
        new[] {1, 1, 2, 2, 3, 3, 4, 4, 4, 5, 5, 5},
        new[] {1, 2, 2, 3, 3, 4, 4, 4, 5, 5, 5, 5},
        new[] {1, 2, 2, 3, 3, 4, 4, 5, 5, 5, 5, 5},
        new[] {2, 2, 3, 3, 4, 4, 5, 5, 5, 5, 5, 6},
        new[] {2, 2, 3, 3, 4, 4, 5, 5, 5, 5, 5, 6},
        new[] {2, 3, 3, 4, 4, 4, 5, 5, 5, 5, 5, 6},
        new[] {3, 3, 3, 4, 4, 4, 5, 5, 5, 5, 6, 6},
        new[] {3, 3, 4, 4, 4, 4, 5, 5, 5, 5, 6, 6},
        new[] {3, 3, 4, 4, 4, 4, 5, 5, 5, 6, 6, 6},
        new[] {3, 3, 4, 4, 4, 4, 5, 5, 6, 6, 6, 6}
    };
}
