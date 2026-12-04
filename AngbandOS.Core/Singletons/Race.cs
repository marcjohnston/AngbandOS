// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal abstract class Race : IGetKey, ISaveGameState
{
    protected Game Game { get; }
    protected Race(Game game)
    {
        Game = game;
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

    public string Key => GetType().Name;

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
    }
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

    protected virtual (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => null;
    public (int, ItemEnhancement)[]? ExperienceLevelAndEnhancementTuples { get; private set; }

    /// <summary>
    /// Returns the current read-only set of generated enhancements.  These enhancements are generated at birth via the <see cref="RegenerateAttributeSets"/> method and do not change.
    /// </summary>
    /// <remarks>
    /// This is state data.
    /// </remarks>
    public (int, ReadOnlyAttributeSet)[]? MinimumExperienceLevelAndEnhancementAttributeSets { get; private set; } = null;

    public abstract int AgeRange { get; }
    public abstract int BaseAge { get; }
    public abstract int MeleeToHit { get; } // THIS HAS BEEN COPIED TO ENHANCEMENT
    public abstract int RangedToHit { get; }
    public abstract int BasePerception { get; }
    public abstract string[] RandomSelectionAvailableCharacterClassesBindingKeys { get; } // Character classes permitted for this race.
    public CharacterClass[] RandomSelectionAvailableCharacterClasses { get; private set; }
    
    public abstract int ExperienceFactor { get; }
    public abstract int HitDieBonus { get; }
    public abstract int InfraVision { get; } // THIS HAS BEEN COPIED TO ENHANCEMENT
    public abstract string Title { get; }

    /// <summary>
    /// Returns the description for the race.  The description is multi-line and has word-breaking macros \n built-in.  The description supports up to 6 lines.
    /// </summary>
    public abstract string Description { get; }

    /// <summary>
    /// Returns the PlayerHistory (Game._backgroundTable) group used to produce the backstory fragments that are joined together on character generation.  Returns
    /// default argument values for races that do not have mutant powers.
    /// </summary>
    public abstract int Chart { get; }

    /// <summary>
    /// Returns a description of the racial powers, if the race has racial powers (HasRacialPowers == true).  Returns (none), by default.
    /// </summary>
    /// <param name="lvl"></param>
    /// <returns></returns>
    public virtual string RacialPowersDescription(int lvl) => "(none)";
    protected abstract string GenerateNameSyllableSetBindingKey { get; }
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
    public virtual string? SelfKnowledge(int level) => null;

    /// <summary>
    /// Returns true, if the race rests until dusk instead of dawn.  Vampires, zombies, spectres and skeletons return true.  Returns false, by default.
    /// </summary>
    public virtual bool RestsTillDuskInsteadOfDawn => false;

    /// <summary>
    /// Returns true, if the race is burned by sunlight.  Only vampires return true.  Returns false, by default.
    /// </summary>
    public virtual bool IsBurnedBySunlight => false;

    /// <summary>
    /// Allows the race to process world.  Does nothing by default.  Vampire races override this method to take a hit when exposed to sunlight.
    /// </summary>
    /// <param name="processWorldEventArgs"></param>
    protected virtual string? TurnCompletedScriptBindingKey => null;

    public IScript? TurnCompletedScript { get; private set; }


    protected virtual string? DisableRegenerationConditionalBindingKey => null;

    /// <summary>
    /// Returns whether or not the regeneration is disabled for the race for each turn.  Returns null, by default; which represents false (in other
    /// words, the regeneration is enabled.)
    /// </summary>
    public Conditional? DisableRegeneration { get; private set; }

    /// <summary>
    /// Returns true, if the race is damaged by darkness.  Returns true, by default.  Only vampires return false.
    /// </summary>
    public virtual bool IsDamagedByDarkness => true;

    /// <summary>
    /// Apply sustenance when consuming a food.  The full value of the food item is gained, by default.  Vampires, golems, skeletons, zombies and spectres override this for lower than full nutritional value.
    /// </summary>
    protected virtual (string? ItemFactoryBindingKey, string SustenanceScriptsBindingKey)[]? SustenanceScriptsBindings => null;

    protected (ItemFactory?, SustenanceScript)[]? SustenanceScripts { get; private set; }

    /// <summary>
    /// Returns a 1 in x chance of smashing the item upon consumption and a message to display to the player, if the item is to be smashed upon consumption.  Returns null, if the item is not smashed.
    /// </summary>
    public virtual (int Chance1In, string SmashMessage)? SmashAfterConsumptionChanceAndMessage => null;

    /// <summary>
    /// Returns null, if the race is not immune to bleeding at any level; otherwise, returns the level at which the race becomes immune to bleeding.  A level of 1, means the race is always immune to bleeding.
    /// </summary>
    public virtual int? ImmuneToBleedingAtLevel => null;

    /// <summary>
    /// Returns true, if the race is susceptible to nether where resistance to nether is mostly negated.  Returns false, by default.  Only spectres return true.
    /// </summary>
    public virtual bool NegatesNetherResistance => false;

    /// <summary>
    /// Returns true, if the race gets a health boost, when projecting nether.  Returns false, by default.  Only spectres return true.
    /// </summary>
    public virtual bool ProjectingNetherRestoresHealth => false;

    /// <summary>
    /// Returns true, if the race is erthereal (can pass through walls).  Only spectres return true.  Returns false, by default.
    /// </summary>
    public virtual bool IsEthereal => false;

    /// <summary>
    /// Returns the name of the <see cref="IScript"/> for the racial powers that are associated to this race or null, if the race has no additional
    /// bonus power.  Returns null, by default.  This property is used to bind the <see cref="RacialPowerScript"/> property during the bind phase.
    /// </summary>
    protected virtual string? RacialPowerScriptBindingKey => null;

    public IScript? RacialPowerScript { get; private set; }

    /// <summary>
    /// Executes the racial power script associated to this race.  If the race doesn't have a racial power, a message is rendered.
    /// </summary>
    public void UseRacialPower()
    {
        if (RacialPowerScript is not null)
        {
            RacialPowerScript.ExecuteScript();
        }
        else
        {
            // Other races don't have powers
            Game.MsgPrint("This race has no bonus power.");
            Game.EnergyUse = 0;
        }
    }

    /// <summary>
    /// Returns true, if characters are automatically outfitted with scrolls of light.  Vampires and spectres return 
    /// true.  Returns false by default.
    /// </summary>
    public virtual bool OutfitsWithScrollsOfLight => false;

    /// <summary>
    /// Return true, if the race automatically gains the first level mutation upon birth.  Only MiriNigri races return true.  Returns false, by default.
    /// </summary>
    public virtual bool AutomaticallyGainsFirstLevelMutationAtBirth => false;

    /// <summary>
    /// Returns a chance (0-100) of the race being immune to a sanity blast.  A chance of 100, means the race is not affected by the sanity blast.  Imps
    /// and mind flayers return 100. Skeletons, zombies, vampires and spectres all return a chance of the players' level + 25.  Returns 0, by default.
    /// </summary>
    public virtual string ChanceOfSanityBlastImmunityExpressionText => "0";
    public Expression ChanceOfSanityBlastImmunityExpression { get; private set; }

    /// <summary>
    /// Returns true, if the race can be stunned.  Returns false, by default.  Only golems return false.
    /// </summary>
    public virtual bool CanBeStunned => true;
}
