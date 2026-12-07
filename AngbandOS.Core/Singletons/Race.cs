// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal class Race : IGetKey, ISaveGameState, IToJson
{
    protected Game Game { get; }
    public Race(Game game, RaceGameConfiguration gameConfiguration)
    {
        Game = game;
        Key = gameConfiguration.GetKey;
        RacialPowerDescriptionBindings = gameConfiguration.RacialPowerDescriptionBindings;
        ExperienceLevelAndEnhancementBindingTuples = gameConfiguration.ExperienceLevelAndEnhancementBindingTuples;
        AgeRange = gameConfiguration.AgeRange;
        BaseAge = gameConfiguration.BaseAge;
        MeleeToHit = gameConfiguration.MeleeToHit;
        RangedToHit = gameConfiguration.RangedToHit;
        BasePerception = gameConfiguration.BasePerception;
        RandomSelectionAvailableCharacterClassesBindingKeys = gameConfiguration.RandomSelectionAvailableCharacterClassesBindingKeys;
        ExperienceFactor = gameConfiguration.ExperienceFactor;
        HitDieBonus = gameConfiguration.HitDieBonus;
        InfraVision = gameConfiguration.InfraVision;
        Title = gameConfiguration.Title;
        Description = gameConfiguration.Description;
        Chart = gameConfiguration.Chart;
        GenerateNameSyllableSetBindingKey = gameConfiguration.GenerateNameSyllableSetBindingKey;
        RestsTillDuskInsteadOfDawn = gameConfiguration.RestsTillDuskInsteadOfDawn;
        IsBurnedBySunlight = gameConfiguration.IsBurnedBySunlight;
        TurnCompletedScriptBindingKey = gameConfiguration.TurnCompletedScriptBindingKey;
        DisableRegenerationConditionalBindingKey = gameConfiguration.DisableRegenerationConditionalBindingKey;
        IsDamagedByDarkness = gameConfiguration.IsDamagedByDarkness;
        SustenanceScriptsBindings = gameConfiguration.SustenanceScriptsBindings;
        SmashAfterConsumptionChanceAndMessage = gameConfiguration.SmashAfterConsumptionChanceAndMessage;
        ImmuneToBleedingAtLevel = gameConfiguration.ImmuneToBleedingAtLevel;
        NegatesNetherResistance = gameConfiguration.NegatesNetherResistance;
        ProjectingNetherRestoresHealth = gameConfiguration.ProjectingNetherRestoresHealth;
        IsEthereal = gameConfiguration.IsEthereal;
        RacialPowerScriptBindingKey = gameConfiguration.RacialPowerScriptBindingKey;
        OutfitsWithScrollsOfLight = gameConfiguration.OutfitsWithScrollsOfLight;
        AutomaticallyGainsFirstLevelMutationAtBirth = gameConfiguration.AutomaticallyGainsFirstLevelMutationAtBirth;
        ChanceOfSanityBlastImmunityExpressionText = gameConfiguration.ChanceOfSanityBlastImmunityExpressionText;
        CanBeStunned = gameConfiguration.CanBeStunned;
    }

    /// <summary>
    /// Refreshed the read-only attribute set.  Performed by the <see cref="UpdateBonusesFlaggedAction"/>.
    /// </summary>
    /// <returns></returns>
    public void RefreshAndSquashAttributeSet()
    {
        EffectiveAttributeSet effectiveAttributeSet = new EffectiveAttributeSet(Game);
        if (MinimumExperienceLevelAndEnhancementAttributeSets is not null)
        {
            foreach ((int minimumExperienceLevel, ReadOnlyAttributeSet attributeSet) in MinimumExperienceLevelAndEnhancementAttributeSets)
            {
                if (Game.ExperienceLevel.Value >= minimumExperienceLevel)
                {
                    effectiveAttributeSet.MergeAttributeSet(attributeSet);
                }
            }
        }
        AttributeSet = effectiveAttributeSet.ToReadOnly();
    }

    /// <summary>
    /// Generates the <see cref="ReadOnlyAttributeSet"/> for each enhancement.  This process should only be done during birth.  The enhancements may have random
    /// configuration embedded and this generate fixes those random values to be used throughout the game.
    /// </summary>
    public void RegenerateAttributeSets()
    {
        if (ExperienceLevelAndEnhancementTuples is null)
        {
            MinimumExperienceLevelAndEnhancementAttributeSets = null;
        }
        else
        {
            List<(int, ReadOnlyAttributeSet)> tupleList = new List<(int, ReadOnlyAttributeSet)>();
            foreach ((int minimumExperienceLevel, ItemEnhancement enhancement) in ExperienceLevelAndEnhancementTuples)
            {
                tupleList.Add((minimumExperienceLevel, enhancement.GenerateAttributeSet()));
            }
            MinimumExperienceLevelAndEnhancementAttributeSets = tupleList.ToArray();
        }
        RefreshAndSquashAttributeSet();
    }

    public GameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(
            (nameof(AttributeSet), saveGameState.CreateDerivedGameStateBag(AttributeSet, typeof(ReadOnlyAttributeSet))),
            (nameof(MinimumExperienceLevelAndEnhancementAttributeSets), saveGameState.CreateTuplesGameStateBag<int, ReadOnlyAttributeSet>(MinimumExperienceLevelAndEnhancementAttributeSets,
                _minimumExperienceLevel => saveGameState.CreateGameStateBag(_minimumExperienceLevel),
                _attributeSet => saveGameState.CreateDerivedGameStateBag(_attributeSet, typeof(ReadOnlyAttributeSet))
        )));
    }

    public string Key { get; set; } 

    public string GetKey => Key;
    public void Bind()
    {
        GenerateNameSyllableSet = Game.SingletonRepository.Get<SyllableSet>(GenerateNameSyllableSetBindingKey);
        RacialPowerScript = Game.SingletonRepository.GetNullable<IScript>(RacialPowerScriptBindingKey);
        ChanceOfSanityBlastImmunityExpression = Game.ParseNumericExpression(ChanceOfSanityBlastImmunityExpressionText);
        ExperienceLevelAndEnhancementTuples = ExperienceLevelAndEnhancementBindingTuples?.Select(((int MinimumExperienceLevel, string ItemEnhancementBindingKey) _item) => (_item.MinimumExperienceLevel, Game.SingletonRepository.Get<ItemEnhancement>(_item.ItemEnhancementBindingKey))).ToArray();
        RandomSelectionAvailableCharacterClasses = Game.SingletonRepository.Get<CharacterClass>(RandomSelectionAvailableCharacterClassesBindingKeys);
        DisableRegeneration = Game.SingletonRepository.GetNullable<Conditional>(DisableRegenerationConditionalBindingKey);
        TurnCompletedScript = Game.SingletonRepository.GetNullable<IScript>(TurnCompletedScriptBindingKey);
        if (SustenanceScriptsBindings is null)
        {
            SustenanceScripts = null;
        }
        else
        {
            List<(ItemFactory?, SustenanceScript)> consumeScriptsList = new();
            foreach ((string? ItemFactoryBindingKey, string ConsumeScriptBindingKey) in SustenanceScriptsBindings)
            {
                ItemFactory? itemFactory = Game.SingletonRepository.GetNullable<ItemFactory>(ItemFactoryBindingKey);
                SustenanceScript consumeScript = Game.SingletonRepository.Get<SustenanceScript>(ConsumeScriptBindingKey);
                consumeScriptsList.Add((itemFactory, consumeScript));
            }
            SustenanceScripts = consumeScriptsList.ToArray();
        }

        if (RacialPowerDescriptionBindings is null)
        {
            RacialPowerDescriptions = null;
        }
        else
        {
            List<(int Level, string ShortTitle, Expression Cost, (string Name, Expression Expression)? Effect, Ability? BasedOnAbility, string Description)> racialPowerDescriptions = new();
            foreach ((int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string Description) in RacialPowerDescriptionBindings)
            {
                Expression costExpression = Game.ParseNumericExpression(CostExpressionText);
                (string Name, Expression Expression)? effect = Effect is null ? null : (Effect.Value.Name, Game.ParseNumericExpression(Effect.Value.ExpressionText));
                Ability? basedOnAbility = Game.SingletonRepository.GetNullable<Ability>(BasedOnAbilityBindingKey);
                racialPowerDescriptions.Add((Level, ShortTitle, costExpression, effect, basedOnAbility, Description));
            }
            RacialPowerDescriptions = racialPowerDescriptions.ToArray();
        }
    }
    protected virtual (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings { get; set; } = null;
    public (int Level, string ShortTitle, Expression CostExpressionText, (string Name, Expression ExpressionText)? Effect, Ability? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptions { get; private set; } = null;
    public SustenanceScript? GetSustenanceScript(ItemFactory itemFactory)
    {
        if (SustenanceScripts is null)
        {
            return null;
        }
        SustenanceScript[] itemFactorySustenanceScripts = SustenanceScripts.Where(((ItemFactory? ItemFactory, SustenanceScript SustenanceScript) _itemFactoryAndSustenanceScript) => _itemFactoryAndSustenanceScript.ItemFactory == itemFactory).Select(((ItemFactory? ItemFactory, SustenanceScript SustenanceScript) _itemFactoryAndSustenanceScript) => _itemFactoryAndSustenanceScript.SustenanceScript).ToArray();
        if (itemFactorySustenanceScripts.Length > 1)
        {
            throw new Exception($"Too many sustenance scripts were found for the {itemFactory.Key} item factory for the {Key} race.");
        }
        if (itemFactorySustenanceScripts.Length == 1)
        {
            return itemFactorySustenanceScripts[0];
        }
        SustenanceScript[] defaultSustenanceScripts = SustenanceScripts.Where(((ItemFactory? ItemFactory, SustenanceScript SustenanceScript) _itemFactoryAndSustenanceScript) => _itemFactoryAndSustenanceScript.ItemFactory is null).Select(((ItemFactory? ItemFactory, SustenanceScript SustenanceScript) _itemFactoryAndSustenanceScript) => _itemFactoryAndSustenanceScript.SustenanceScript).ToArray();
        if (defaultSustenanceScripts.Length > 1)
        {
            throw new Exception($"Too many default sustenance scripts were found for the {Key} race.");
        }
        if (defaultSustenanceScripts.Length == 1)
        {
            return defaultSustenanceScripts[0];
        }
        return null;
    }

    public void RestoreGame(RestoreGameState restoreGameState) 
    { 
        AttributeSet = restoreGameState.GetByKey(nameof(AttributeSet)).GetDerivedReference<ReadOnlyAttributeSet>(_restoreGameState => new ReadOnlyAttributeSet(Game, _restoreGameState));
        MinimumExperienceLevelAndEnhancementAttributeSets = restoreGameState.GetByKey(nameof(MinimumExperienceLevelAndEnhancementAttributeSets)).GetTuplesOrDefault<int, ReadOnlyAttributeSet>(
            _restoreGameState => _restoreGameState.GetInt(),
            _restoreGameState => _restoreGameState.GetDerivedReference<ReadOnlyAttributeSet>(_restoreGameState => new ReadOnlyAttributeSet(Game, _restoreGameState)));
    }
    public void InitializationComplete() { }

    /// <summary>
    /// Represents a set of generated attributes.
    /// </summary>
    public ReadOnlyAttributeSet AttributeSet { get; private set; }

    protected virtual (int, string)[]? ExperienceLevelAndEnhancementBindingTuples { get; set; } = null;
    public (int, ItemEnhancement)[]? ExperienceLevelAndEnhancementTuples { get; private set; }

    /// <summary>
    /// Returns the current read-only set of generated enhancements.  These enhancements are generated at birth via the <see cref="RegenerateAttributeSets"/> method and do not change.
    /// </summary>
    /// <remarks>
    /// This is state data.
    /// </remarks>
    public (int, ReadOnlyAttributeSet)[]? MinimumExperienceLevelAndEnhancementAttributeSets { get; private set; } = null;

    public virtual int AgeRange { get; set; }
    public virtual int BaseAge { get; set; }
    public virtual int MeleeToHit { get; set; } // THIS HAS BEEN COPIED TO ENHANCEMENT
    public virtual int RangedToHit { get; set; }
    public virtual int BasePerception { get; set; }
    public virtual string[] RandomSelectionAvailableCharacterClassesBindingKeys { get; } // Character classes permitted for this race.
    public CharacterClass[] RandomSelectionAvailableCharacterClasses { get; private set; }
    
    public virtual int ExperienceFactor { get; set; }
    public virtual int HitDieBonus { get; set; }
    public virtual int InfraVision { get; set; } // THIS HAS BEEN COPIED TO ENHANCEMENT
    public virtual string Title { get; set; }

    /// <summary>
    /// Returns the description for the race.  The description is multi-line and has word-breaking macros \n built-in.  The description supports up to 6 lines.
    /// </summary>
    public virtual string Description { get; set; }

    /// <summary>
    /// Returns the PlayerHistory (Game._backgroundTable) group used to produce the backstory fragments that are joined together on character generation.  Returns
    /// default argument values for races that do not have mutant powers.
    /// </summary>
    public virtual int Chart { get; set; }

    /// <summary>
    /// Returns a description of the racial powers, if the race has racial powers (HasRacialPowers == true).  Returns (none), by default.
    /// </summary>
    /// <param name="lvl"></param>
    /// <returns></returns>
    public string RacialPowerDescription(int level)
    {
        string? description = null;
        string defaultDescription = "(none)";

        if (RacialPowerDescriptions is not null && RacialPowerDescriptions.Length > 0)
        {
            // Loop through each of the racial power definitions sorted by level from highest to lowest.
            foreach ((int Level, string ShortTitle, Expression CostExpression, (string Name, Expression EffectExpression)? Effect, Ability? BasedOnAbility, string SelfKnowledgeMessage) in RacialPowerDescriptions.OrderByDescending(x => x.Level))
            {
                if (level >= Level)
                {
                    description = $"{ShortTitle.PadLeft(18)} (racial, ";
                    IntegerExpression costIntegerValue = Game.ComputeIntegerExpression(CostExpression);
                    description += $"cost {costIntegerValue.Value}";
                    if (Effect is not null)
                    {
                        IntegerExpression effectIntegerValue = Game.ComputeIntegerExpression(Effect.Value.EffectExpression);
                        description += $", {Effect.Value.Name} {effectIntegerValue.Minimize(Game.GetExpressionProviders()).Text}";
                    }
                    if (BasedOnAbility is not null)
                    {
                        description += $", {BasedOnAbility.Abbreviation} based";
                    }
                    description += ")";
                    return description;
                }
                else if (description is null)
                {
                    // Provide a default unusable description for the racial power if the character is not yet high enough level to use any of them.
                    // We do not do a return because the lowest/first available racial power description is used.
                    defaultDescription = $"{ShortTitle.PadLeft(18)} (racial, unusable until level {Level})";
                }
            }
        }

        // There were no matching racial power definitions.
        if (description is null)
        {
            description = defaultDescription;
        }
        return description; // Description will never be null.
    }
    protected virtual string GenerateNameSyllableSetBindingKey { get; set; }
    public SyllableSet GenerateNameSyllableSet { get; private set; }

    /// <summary>
    /// Create a random name for a character based on their race.
    /// </summary>
    public string CreateRandomName() => GenerateNameSyllableSet.GenerateName();

    /// <summary>
    /// Returns a description of the racial power/self knowledge or null, if the race has no additional self knowledge.  Return null, by default.
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public string? SelfKnowledge(int level)
    {
        if (RacialPowerDescriptions is null || RacialPowerDescriptions.Length == 0)
        {
            return null;
        }

        // Loop through each of the racial power definitions sorted by level from highest to lowest.
        foreach ((int Level, string ShortTitle, Expression CostExpression, (string Name, Expression EffectExpression)? Effect, Ability? BasedOnAbility, string SelfKnowledgeMessage) in RacialPowerDescriptions.OrderByDescending(x => x.Level))
        {
            if (level >= Level)
            {
                string selfKnowledgeMessage = SelfKnowledgeMessage;
                if (Effect is not null)
                {
                    string minimizedEffect = Effect.Value.EffectExpression.Minimize(Game.GetExpressionProviders()).Text;
                    selfKnowledgeMessage += $", {Effect.Value.Name} {minimizedEffect}";
                }
                IntegerExpression costIntegerValue = Game.ComputeIntegerExpression(CostExpression);
                selfKnowledgeMessage += $", (cost {costIntegerValue.Value}).";
                return selfKnowledgeMessage;
            }
        }

        // There were no matching racial power definitions.
        return null;
    }

    /// <summary>
    /// Returns the entity serialized into a Json string.
    /// </summary>
    /// <returns></returns>
    public string ToJson()
    {
        RaceGameConfiguration definition = new RaceGameConfiguration()
        {
            Key = Key,
            RacialPowerDescriptionBindings = RacialPowerDescriptionBindings,
            ExperienceLevelAndEnhancementBindingTuples = ExperienceLevelAndEnhancementBindingTuples,
            AgeRange = AgeRange,
            BaseAge = BaseAge,
            MeleeToHit = MeleeToHit,
            RangedToHit = RangedToHit,
            BasePerception = BasePerception,
            RandomSelectionAvailableCharacterClassesBindingKeys = RandomSelectionAvailableCharacterClassesBindingKeys,
            ExperienceFactor = ExperienceFactor,
            HitDieBonus = HitDieBonus,
            InfraVision = InfraVision,
            Title = Title,
            Description = Description,
            Chart = Chart,
            GenerateNameSyllableSetBindingKey = GenerateNameSyllableSetBindingKey,
            RestsTillDuskInsteadOfDawn = RestsTillDuskInsteadOfDawn,
            IsBurnedBySunlight = IsBurnedBySunlight,
            TurnCompletedScriptBindingKey = TurnCompletedScriptBindingKey,
            DisableRegenerationConditionalBindingKey = DisableRegenerationConditionalBindingKey,
            IsDamagedByDarkness = IsDamagedByDarkness,
            SustenanceScriptsBindings = SustenanceScriptsBindings,
            SmashAfterConsumptionChanceAndMessage = SmashAfterConsumptionChanceAndMessage,
            ImmuneToBleedingAtLevel = ImmuneToBleedingAtLevel,
            NegatesNetherResistance = NegatesNetherResistance,
            ProjectingNetherRestoresHealth = ProjectingNetherRestoresHealth,
            IsEthereal = IsEthereal,
            RacialPowerScriptBindingKey = RacialPowerScriptBindingKey,
            OutfitsWithScrollsOfLight = OutfitsWithScrollsOfLight,
            AutomaticallyGainsFirstLevelMutationAtBirth = AutomaticallyGainsFirstLevelMutationAtBirth,
            ChanceOfSanityBlastImmunityExpressionText = ChanceOfSanityBlastImmunityExpressionText,
            CanBeStunned = CanBeStunned,
        };
        return JsonSerializer.Serialize(definition, Game.GetJsonSerializerOptions());
    }

    /// <summary>
    /// Returns true, if the race rests until dusk instead of dawn.  Vampires, zombies, spectres and skeletons return true.  Returns false, by default.
    /// </summary>
    public virtual bool RestsTillDuskInsteadOfDawn { get; set; } = false;

    /// <summary>
    /// Returns true, if the race is burned by sunlight.  Only vampires return true.  Returns false, by default.
    /// </summary>
    public virtual bool IsBurnedBySunlight { get; set; } = false;

    /// <summary>
    /// Allows the race to process world.  Does nothing by default.  Vampire races override this method to take a hit when exposed to sunlight.
    /// </summary>
    /// <param name="processWorldEventArgs"></param>
    protected virtual string? TurnCompletedScriptBindingKey { get; set; } = null;

    public IScript? TurnCompletedScript { get; private set; }


    protected virtual string? DisableRegenerationConditionalBindingKey { get; set; } = null;

    /// <summary>
    /// Returns whether or not the regeneration is disabled for the race for each turn.  Returns null, by default; which represents false (in other
    /// words, the regeneration is enabled.)
    /// </summary>
    public Conditional? DisableRegeneration { get; private set; }

    /// <summary>
    /// Returns true, if the race is damaged by darkness.  Returns true, by default.  Only vampires return false.
    /// </summary>
    public virtual bool IsDamagedByDarkness { get; set; } = true;

    /// <summary>
    /// Apply sustenance when consuming a food.  The full value of the food item is gained, by default.  Vampires, golems, skeletons, zombies and spectres override this for lower than full nutritional value.
    /// </summary>
    protected virtual (string? ItemFactoryBindingKey, string SustenanceScriptsBindingKey)[]? SustenanceScriptsBindings { get; set; } = null;

    protected (ItemFactory?, SustenanceScript)[]? SustenanceScripts { get; private set; }

    /// <summary>
    /// Returns a 1 in x chance of smashing the item upon consumption and a message to display to the player, if the item is to be smashed upon consumption.  Returns null, if the item is not smashed.
    /// </summary>
    public virtual (int Chance1In, string SmashMessage)? SmashAfterConsumptionChanceAndMessage { get; set; } = null;

    /// <summary>
    /// Returns null, if the race is not immune to bleeding at any level; otherwise, returns the level at which the race becomes immune to bleeding.  A level of 1, means the race is always immune to bleeding.
    /// </summary>
    public virtual int? ImmuneToBleedingAtLevel { get; set; } = null;

    /// <summary>
    /// Returns true, if the race is susceptible to nether where resistance to nether is mostly negated.  Returns false, by default.  Only spectres return true.
    /// </summary>
    public virtual bool NegatesNetherResistance { get; set; } = false;

    /// <summary>
    /// Returns true, if the race gets a health boost, when projecting nether.  Returns false, by default.  Only spectres return true.
    /// </summary>
    public virtual bool ProjectingNetherRestoresHealth { get; set; } = false;

    /// <summary>
    /// Returns true, if the race is erthereal (can pass through walls).  Only spectres return true.  Returns false, by default.
    /// </summary>
    public virtual bool IsEthereal { get; set; } = false;

    /// <summary>
    /// Returns the name of the <see cref="IScript"/> for the racial powers that are associated to this race or null, if the race has no additional
    /// bonus power.  Returns null, by default.  This property is used to bind the <see cref="RacialPowerScript"/> property during the bind phase.
    /// </summary>
    protected virtual string? RacialPowerScriptBindingKey { get; set; } = null;

    public IScript? RacialPowerScript { get; private set; }

    /// <summary>
    /// Returns true, if characters are automatically outfitted with scrolls of light.  Vampires and spectres return 
    /// true.  Returns false by default.
    /// </summary>
    public virtual bool OutfitsWithScrollsOfLight { get; set; } = false;

    /// <summary>
    /// Return true, if the race automatically gains the first level mutation upon birth.  Only MiriNigri races return true.  Returns false, by default.
    /// </summary>
    public virtual bool AutomaticallyGainsFirstLevelMutationAtBirth { get; set; } = false;

    /// <summary>
    /// Returns a chance (0-100) of the race being immune to a sanity blast.  A chance of 100, means the race is not affected by the sanity blast.  Imps
    /// and mind flayers return 100. Skeletons, zombies, vampires and spectres all return a chance of the players' level + 25.  Returns 0, by default.
    /// </summary>
    public virtual string ChanceOfSanityBlastImmunityExpressionText { get; set; } = "0";
    public Expression ChanceOfSanityBlastImmunityExpression { get; private set; }

    /// <summary>
    /// Returns true, if the race can be stunned.  Returns false, by default.  Only golems return false.
    /// </summary>
    public virtual bool CanBeStunned { get; set; } = true;
}
