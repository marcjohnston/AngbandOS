// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
using System.Reflection;
namespace AngbandOS.Core;

/// <summary>
/// Represents a repository for all game singletons.
/// </summary>
internal sealed class SingletonRepository : ISaveGameState
{
    #region Constructors
    public SingletonRepository(Game game)
    {
        Game = game;
    }
    #endregion

    #region Publics
    public GameStateBag? SaveGame(SaveGameState saveGameState)
    {
        // The singleton repository is going to use a dictionary for all of the singletons.  The IGetKey will provide the unique key.
        var result = new Dictionary<string, GameStateBag>();

        // Attributes must be serialized first as some of the singletons will require them.
        foreach (IGetKey singleton in _allSingletonsList)
        {
            string key = singleton.GetKey;
            if (key == "MetallicRedCentipedeMonsterRace")
            {
            }
            GameStateBag singletonGameStateBag = saveGameState.CreateDerivedGameStateBag(singleton); // TODO: this should be converted to a list of derived types for every singleton
            result.Add(key, singletonGameStateBag);
        }
        return new DictionaryGameStateBag(result, false);
    }

    /// <summary>
    /// Returns a <see cref="WeightedRandom"/> object with all of the entities in the <typeparamref name="T""Tx"/> repository.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public WeightedRandom<T> ToWeightedRandom<T>(Func<T, bool>? predicate = null)
    {
        string typeName = typeof(T).Name;
        T[] list = _allGenericRepositoriesDictionary[typeName].Get<T>();
        return new WeightedRandom<T>(Game, list, predicate);
    }

    private GenericRepository? ValidateAndLookupRepository<T>()
    {
        string typeName = typeof(T).Name;
        if (!_allGenericRepositoriesDictionary.TryGetValue(typeName, out GenericRepository? genericRepository))
        {
            throw new Exception($"The {typeof(T).Name} singleton interface was not registered.");
        }
        return genericRepository;
    }

    /// <summary>
    /// Returns the singleton from the repository specified by the <typeparamref name="T"/> type referenced by the unique key identifier <paramref name="key"/> or null if <paramref name="key"/> is null.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="key"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public T? GetNullable<T>(string? key) where T : class // TODO: WHY CANT THIS BE where T: IGETKEY
    {
        // Check to see if the dictionary has a dictionary for this type of object.
        GenericRepository? genericRepository = ValidateAndLookupRepository<T>();

        if (key == null)
        {
            return default;
        }

        T? value = TryGet<T>(key);
        if (value == null)
        {
            throw new Exception($"The {typeof(T).Name} repository was registered but the singleton {key} does not exist.\n\n1. Ensure the {nameof(IGetKey)} interface was implemented on the {typeof(T).Name} class.\n\n2. There is only one private constructor for system singletons and that it only accepts the Game parameter or a public constructor for configuration loaded singletons that takes the Game and GameConfiguration parameters.\n\n3. The singletons are either loaded from the Assembly or the configuration and 4. The configuration collection is loaded using the LoadFromConfiguration for configured singletons.\n\n");
        }
        return value;
    }

    public T? TryGetNullable<T>(string? key) where T : class // TODO: WHY CANT THIS BE where T: IGETKEY
    {
        if (key is null)
        {
            return default;
        }
        return TryGet<T>(key);
    }

    /// <summary>
    /// Retrieves an API Object by its <paramref name="key"/> from the registered repository (see <see cref="RegisterIndex"/> for more information) of type <typeparamref name="T"/> and returns null, if it isn't found.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="key"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public T? TryGet<T>(string key) where T : class // TODO: WHY CANT THIS BE where T: IGETKEY
    {
        ValidateNonNullKey(key);

        // Check to see if the dictionary has a dictionary for this type of object.
        GenericRepository? genericRepository = ValidateAndLookupRepository<T>();

        // We will only take the last token when a period is found.  This is to support game-packs use of the nameof(*Enum.object) references.  The enum is included as the first token and needs to be removed.
        // Composite keyed objects will use a dash.
        string[] keyTokens = key.Split('.');
        key = keyTokens[keyTokens.Length - 1];

        // Retrieve the singleton by key name.
        if (!genericRepository.Dictionary.TryGetValue(key, out object? singleton))
        {
            return default;
        }
        return (T)singleton;
    }

    //public static (T1, T2, T3)[]? BindTuplesOrDefault<T1, T2, T3>((T1, T2, T3)[]? tuples, Func<(T1 Value1, T2 Value2, T3 Value3), T1> Value1, Func<(T1 Value1, T2 Value2, T3 Value3), T2> Value2, Func<(T1 Value1, T2 Value2, T3 Value3), T3> Value3)
    //{
    //    if (tuples is null)
    //    {
    //        return null;
    //    }

    //    List<(T1, T2, T3)> boundTupleList = new List<(T1, T2, T3)>();
    //    foreach ((T1, T2, T3) tuple in tuples)
    //    {
    //        T1 t1Value = Value1(tuple);
    //        T2 t2Value = Value2(tuple);
    //        T3 t3Value = Value3(tuple);
    //        (T1, T2, T3) boundTuple = (t1Value, t2Value, t3Value);
    //        boundTupleList.Add(boundTuple);
    //    }
    //    return boundTupleList.ToArray();
    //}

    /// <summary>
    /// Retrieves an API Object by its <paramref name="key"/> from the registered repository (see <see cref="RegisterIndex"/> for more information) of type <typeparamref name="T"/> and throws an exception if it isn't found.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="key"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public T Get<T>(string key) where T : class // TODO: WHY CANT THIS BE where T: IGETKEY
    {
        ValidateNonNullKey(key);

        T? singleton = GetNullable<T>(key);
        if (singleton == null)
        {
            throw new Exception($"The singleton {typeof(T).Name}.{key} does not exist.");
        }
        return singleton;
    }

    public T GetFromEnum<T, TEnum>(TEnum enumValue) where T : class where TEnum : Enum
    {
        string? enumName = Enum.GetName(typeof(TEnum), enumValue);
        if (enumName is null)
        {
            throw new Exception($"The {typeof(TEnum).Name} enum value {enumValue} does not exist.");
        }
        T? singleton = Get<T>(enumName);
        if (singleton == null)
        {
            throw new Exception($"The singleton {typeof(T).Name}.{enumName} does not exist.");
        }
        return singleton;
    }

    public T? GetFromEnumOrDefault<T, TEnum>(TEnum? enumValue) where T : class where TEnum : struct, Enum
    {
        if (enumValue is null)
        {
            return default;
        }
        return GetFromEnum<T, TEnum>(enumValue.Value);
    }

    //public int GetIndex<T>(T singleton) where T : class
    //{
    //    string typeName = typeof(T).Name;
    //    return _allGenericRepositoriesDictionary[typeName].GetIndex(singleton);
    //}

    /// <summary>
    /// Returns an array of singletons from the repository specified by the <typeparamref name="T"/> type that are references by the unique key
    /// identifiers <paramref name="keys"/> or null if <paramref name="keys"/> is null.  If any of the singletons do not exist, an exception is thrown.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="key"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public T[]? GetNullable<T>(string[]? keys) where T : class // TODO: WHY CANT THIS BE where T: IGETKEY
    {
        if (keys == null)
        {
            return null;
        }
        return Get<T>(keys);
    }

    /// <summary>
    /// Returns an array of all of the singletons from the repository specified by the <typeparamref name="T"/> type.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public T[] Get<T>() where T : class // TODO: WHY CANT THIS BE where T: IGETKEY (BECAUSE WE DO THINGS LIKE .Get<ICHANGETRACKER>
    {
        string typeName = typeof(T).Name;
        return _allGenericRepositoriesDictionary[typeName].Get<T>();
    }

    /// <summary>
    /// Returns the number of API Objects in a registered repository (see <see cref="RegisterIndex"/> for more information).
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public int Count<T>()
    {
        string typeName = typeof(T).Name;
        return _allGenericRepositoriesDictionary[typeName].Count;
    }

    /// <summary>
    /// Returns an array of API Objects from the registered repository (see <see cref="RegisterIndex"/> for more information) of type <typeparamref name="T"/> by their unique key 
    /// identifiers <paramref name="keys"/>.  If any the singletons do not exist, an exception is thrown.  Empty arrays are supported and will return an empty array.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="key"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public T[] Get<T>(string[] keys) where T : class // TODO: WHY CANT THIS BE where T: IGETKEY
    {
        List<T> results = new List<T>();
        foreach (string key in keys)
        {
            results.Add(Get<T>(key));
        }
        return results.ToArray();
    }

    private void ValidateNonNullKey(string? key)
    {
        if (key == null)
        {
            throw new Exception($"A null key has been presented to a non-nullable binding request.  Use the {nameof(GetNullable)} method.");
        }
    }

    /// <summary>
    /// Returns the singleton at a specific zero-based index.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="index"></param>
    /// <returns></returns>
    public T Get<T>(int index) where T : class // TODO: WHY CANT THIS BE where T: IGETKEY
    {
        string typeName = typeof(T).Name;
        return (T)_allGenericRepositoriesDictionary[typeName].List[index];
    }

    /// <summary>
    /// Performs the load phase of the singleton repository.  This phase reads all of the types from the assembly and adds it into its respective
    /// collection--if the ExcludeFromRepository property returns false.  If the ExcludeFromRepository is true, the singleton object will be discarded.
    /// </summary>
    /// <param name="gameConfiguration"></param>
    /// <param name="gameStateBag">Supply the <see cref="GameStateBag"/> that contains the field values for the singletons to rehydrate with.  The <see cref="GameStateBag"/> must be an instance of the <see cref="DictionaryGameStateBag"/>.</param>
    public void LoadAndBind(GameConfiguration gameConfiguration, RestoreGameState? restoreGameState)
    {
        // These are the types to load from the assembly.  The interfaces that are not registered here will be registered just before the configuration is loaded.
        RegisterIndex<IGetKey>(); // This repository should be needed, it is capable of retrieving all singletons.
        RegisterIndex<IActivateItemScript>();
        RegisterIndex<IAimWandScript>();
        RegisterIndex<IBoolValue>();
        RegisterIndex<ICastSpellScript>();
        RegisterIndex<IChangeTracker>();
        RegisterIndex<IDateAndTimeValue>();
        RegisterIndex<IEatOrQuaffScript>();
        RegisterIndex<IEnhancementScript>();
        RegisterIndex<IGameCommandScript>();
        RegisterIndex<IIntValue>();
        RegisterIndex<IItemEnhancement>();
        RegisterIndex<IMonsterSelector>();
        RegisterIndex<ITextValue>();
        RegisterIndex<IReadScrollOrUseStaffScript>();
        RegisterIndex<IScript>();
        RegisterIndex<IScriptBool>();
        RegisterIndex<IScriptItem>();
        RegisterIndex<IScriptItemGridTile>();
        RegisterIndex<IScriptItemInt>();
        RegisterIndex<IScriptItemMonster>();
        RegisterIndex<IScriptMonster>();
        RegisterIndex<IScriptMonsterMonster>();
        RegisterIndex<IStoreCommandScript>();
        RegisterIndex<IStringValue>();
        RegisterIndex<IUsedScript>();
        RegisterIndex<IZapRodScript>();

        // Not configurable yet
        RegisterIndex<Ability>();
        RegisterIndex<ActivationWeightedRandom>();
        RegisterIndex<ActiveMutationScript>();
        RegisterIndex<Alignment>();
        RegisterIndex<AlterAction>();
        RegisterIndex<ArtifactBias>();
        RegisterIndex<AttackEffect>();
        RegisterIndex<Attribute>();
        RegisterIndex<BoolField>();
        RegisterIndex<BoolFunction>();
        RegisterIndex<CharacterClass>();
        RegisterIndex<BirthStage>();
        RegisterIndex<DateTimeField>();
        RegisterIndex<EquipmentInventoryContainer>();
        RegisterIndex<FixedArtifact>();
        RegisterIndex<FlaggedAction>();
        RegisterIndex<GridTileScript>();
        RegisterIndex<IntField>();
        RegisterIndex<ItemAction>();
        RegisterIndex<ItemEffect>();
        RegisterIndex<ItemMatch>();
        RegisterIndex<ItemQualityRating>();
        RegisterIndex<Justification>();
        RegisterIndex<LearnedKnowledge>();
        RegisterIndex<MartialArtsEffect>();
        RegisterIndex<MonsterEffect>();
        RegisterIndex<MonsterFilter>();
        RegisterIndex<MonsterRaceFilter>();
        RegisterIndex<MonsterSelector>();
        RegisterIndex<MonsterSpell>();
        RegisterIndex<Mutation>();
        RegisterIndex<MutationAttackType>();
        RegisterIndex<NullableMonsterField>();
        RegisterIndex<PlayerEffectUniversalScript>();
        RegisterIndex<ProbabilityExpression>();
        RegisterIndex<Reward>();
        RegisterIndex<RoomLayout>();
        RegisterIndex<SpellResistantDetection>();
        RegisterIndex<StringField>();
        RegisterIndex<Timer>();
        RegisterIndex<UniversalScript>();
        RegisterIndex<InventoryContainer>();
        RegisterIndex<Widget>(); // View will be loading different types of widgets, so we need them registered to retrieval.
        RegisterIndex<ChangeTracker>();

        // Load system singletons.
        LoadAllAssemblyTypes<IGetKey>(restoreGameState);

#if DEBUG
        // Validate the system scripts exist, before we load the user configurable ones.
        ValidateSystemScriptsEnum();
#endif

        // Preload
        LoadFromConfiguration<BitwiseOrAttribute, BitwiseOrAttributeGameConfiguration>(gameConfiguration.OrAttributes, restoreGameState);
        LoadFromConfiguration<SummationAttribute, SummationAttributeGameConfiguration>(gameConfiguration.SumAttributes, restoreGameState);
        LoadFromConfiguration<ScriptsAttribute, ScriptsAttributeGameConfiguration>(gameConfiguration.ScriptsAttributes, restoreGameState);

        // We need to cache the attributes because other singleton require them to be available during the load phase.  We also sort them so that we can debug them easier.
        Game.CachedAttributes = Game.SingletonRepository.Get<Attribute>().OrderBy(_attribute => _attribute.Key).ToArray();

        // Now load the user-configured singletons.  These singletons have been exported to the GamePack.
        LoadFromConfiguration<AbilityScoreScript, AbilityScoreScriptGameConfiguration>(gameConfiguration.AbilityScoreScripts, restoreGameState);
        LoadFromConfiguration<Activation, ActivationGameConfiguration>(gameConfiguration.Activations, restoreGameState);
        LoadFromConfiguration<Animation, AnimationGameConfiguration>(gameConfiguration.Animations, restoreGameState);
        LoadFromConfiguration<ArtifactBiasWeightedRandom, ArtifactBiasWeightedRandomGameConfiguration>(gameConfiguration.ArtifactBiasWeightedRandoms, restoreGameState);
        LoadFromConfiguration<Attack, AttackGameConfiguration>(gameConfiguration.Attacks, restoreGameState);
        LoadFromConfiguration<AttributeFilter, AttributeFilterGameConfiguration>(gameConfiguration.AttributeFilters, restoreGameState);
        LoadFromConfiguration<Conditional, ConditionalGameConfiguration>(gameConfiguration.ProductOfSumsBoolFunctions, restoreGameState);
        LoadFromConfiguration<InnateTotals, InnateTotalsGameConfiguration>(gameConfiguration.CharacterClassAndRaceInnateTotals, restoreGameState); // Composite singleton
        LoadFromConfiguration<CharacterClassSpell, CharacterClassSpellGameConfiguration>(gameConfiguration.ClassSpells, restoreGameState);
        LoadFromConfiguration<ChestTrap, ChestTrapGameConfiguration>(gameConfiguration.ChestTraps, restoreGameState);
        LoadFromConfiguration<ChestTrapCombination, ChestTrapCombinationGameConfiguration>(gameConfiguration.ChestTrapCombinations, restoreGameState);
        LoadFromConfiguration<ConditionalWidget, ConditionalWidgetGameConfiguration>(gameConfiguration.ConditionalWidgets, restoreGameState);
        LoadFromConfiguration<ConditionalScript, ConditionalScriptGameConfiguration>(gameConfiguration.ConditionalScripts, restoreGameState);
        LoadFromConfiguration<CauseWoundsMonsterSpell, CauseWoundsMonsterSpellGameConfiguration>(gameConfiguration.CauseWoundsMonsterSpells, restoreGameState);
        LoadFromConfiguration<DateWidget, DateWidgetGameConfiguration>(gameConfiguration.DateWidgets, restoreGameState);
        LoadFromConfiguration<DamageLearnedKnowledge, DamageLearnedKnowledgeGameConfiguration>(gameConfiguration.DamageLearnedKnowledges, restoreGameState);
        LoadFromConfiguration<DungeonGuardian, DungeonGuardianGameConfiguration>(gameConfiguration.DungeonGuardians, restoreGameState);
        LoadFromConfiguration<Dungeon, DungeonGameConfiguration>(gameConfiguration.Dungeons, restoreGameState);
        LoadFromConfiguration<DurationLearnedKnowledge, DurationLearnedKnowledgeGameConfiguration>(gameConfiguration.DurationLearnedKnowledges, restoreGameState);
        LoadFromConfiguration<ExperienceLearnedKnowledge, ExperienceLearnedKnowledgeGameConfiguration>(gameConfiguration.ExperienceLearnedKnowledges, restoreGameState);
        LoadFromConfiguration<GameCommand, GameCommandGameConfiguration>(gameConfiguration.GameCommands, restoreGameState);
        LoadFromConfiguration<GameMessageWidget, GameMessageWidgetGameConfiguration>(gameConfiguration.GameMessageWidgets, restoreGameState);
        // Formats are rebuilt from configuration on every load. Older saves have no IDs for them.
        LoadFromConfiguration<ExceptionalNotation, ExceptionalNotationGameConfiguration>(gameConfiguration.ExceptionalNotations, null);
        LoadFromConfiguration<AdjustmentTable, AdjustmentTableGameConfiguration>(gameConfiguration.AdjustmentTables, restoreGameState);
        LoadFromConfiguration<Gender, GenderGameConfiguration>(gameConfiguration.Genders, restoreGameState);
        LoadFromConfiguration<God, GodGameConfiguration>(gameConfiguration.Gods, restoreGameState);
        LoadFromConfiguration<HelpGroup, HelpGroupGameConfiguration>(gameConfiguration.HelpGroups, restoreGameState);
        LoadFromConfiguration<IntWidget, IntWidgetGameConfiguration>(gameConfiguration.IntWidgets, restoreGameState);
        LoadFromConfiguration<ItemClass, ItemClassGameConfiguration>(gameConfiguration.ItemClasses, restoreGameState);
        LoadFromConfiguration<ItemEnhancement, ItemEnhancementGameConfiguration>(gameConfiguration.ItemEnhancements, restoreGameState);
        LoadFromConfiguration<ItemEnhancementWeightedRandom, ItemEnhancementWeightedRandomGameConfiguration>(gameConfiguration.ItemEnhancementWeightedRandoms, restoreGameState);       
        LoadFromConfiguration<ItemIdentification, ItemIdentificationGameConfiguration>(gameConfiguration.ItemIdentifications, restoreGameState);
        LoadFromConfiguration<ItemFactory, ItemFactoryGameConfiguration>(gameConfiguration.ItemFactories, restoreGameState);
        LoadFromConfiguration<ItemFactoryWeightedRandom, ItemFactoryWeightedRandomGameConfiguration>(gameConfiguration.ItemFactoryWeightedRandoms, restoreGameState);
        LoadFromConfiguration<ItemFilter, ItemFilterGameConfiguration>(gameConfiguration.ItemFilters, restoreGameState);
        LoadFromConfiguration<ItemFlavor, ItemFlavorGameConfiguration>(gameConfiguration.ItemFlavors, restoreGameState);
        LoadFromConfiguration<MappedSpellScript, MappedSpellScriptGameConfiguration>(gameConfiguration.MappedSpellScripts, restoreGameState);
        LoadFromConfiguration<MappedItemEnhancement, MappedItemEnhancementGameConfiguration>(gameConfiguration.MappedItemEnhancements, restoreGameState);
        LoadFromConfiguration<MapWidget, MapWidgetGameConfiguration>(gameConfiguration.MapWidgets, restoreGameState);
        LoadFromConfiguration<MartialArtsAttack, MartialArtsAttackGameConfiguration>(gameConfiguration.MartialArtsAttacks, restoreGameState);
        LoadFromConfiguration<MaxRangedWidget, MaxRangedWidgetGameConfiguration>(gameConfiguration.MaxRangedWidgets, restoreGameState);
        LoadFromConfiguration<MonsterRace, MonsterRaceGameConfiguration>(gameConfiguration.MonsterRaces, restoreGameState);
        LoadFromConfiguration<OutfitManifest, OutfitManifestGameConfiguration>(gameConfiguration.OutfitManifests, restoreGameState); // Composite singleton    
        LoadFromConfiguration<Patron, PatronGameConfiguration>(gameConfiguration.Patrons, restoreGameState);
        LoadFromConfiguration<PhysicalAttributeSet, PhysicalAttributeSetGameConfiguration>(gameConfiguration.PhysicalAttributeSets, restoreGameState);
        LoadFromConfiguration<Plural, PluralGameConfiguration>(gameConfiguration.Plurals, restoreGameState);
        LoadFromConfiguration<ProjectileGraphic, ProjectileGraphicGameConfiguration>(gameConfiguration.ProjectileGraphics, restoreGameState);
        LoadFromConfiguration<Projectile, ProjectileGameConfiguration>(gameConfiguration.Projectiles, restoreGameState);
        LoadFromConfiguration<ProjectileMonsterSpell, ProjectileMonsterSpellGameConfiguration>(gameConfiguration.ProjectileMonsterSpells, restoreGameState);
        LoadFromConfiguration<ProjectileScript, ProjectileScriptGameConfiguration>(gameConfiguration.ProjectileScripts, restoreGameState);
        LoadFromConfiguration<ProjectileScriptWeightedRandom, ProjectileScriptWeightedRandomGameConfiguration>(gameConfiguration.ProjectileWeightedRandomScripts, restoreGameState);
        LoadFromConfiguration<Race, RaceGameConfiguration>(gameConfiguration.Races, restoreGameState);
        LoadFromConfiguration<RaceGender, RaceGenderGameConfiguration>(gameConfiguration.RaceGenders, restoreGameState); // Composite singleton
        LoadFromConfiguration<RacePower, RacePowerGameConfiguration>(gameConfiguration.RacialPowers, restoreGameState); // Composite singleton
        LoadFromConfiguration<RacialPowerTest, RacialPowerTestGameConfiguration>(gameConfiguration.RacialPowerTests, restoreGameState);
        LoadFromConfiguration<RangedWidget, RangedWidgetGameConfiguration>(gameConfiguration.RangedWidgets, restoreGameState);
        LoadFromConfiguration<RangedWeaponBonus, RangedWeaponBonusGameConfiguration>(gameConfiguration.RangedWeaponBonuses, restoreGameState);
        LoadFromConfiguration<RangeLearnedKnowledge, RangeLearnedKnowledgeGameConfiguration>(gameConfiguration.RangeLearnedKnowledges, restoreGameState);
        LoadFromConfiguration<Realm, RealmGameConfiguration>(gameConfiguration.Realms, restoreGameState);
        LoadFromConfiguration<RealmCharacterClass, RealmCharacterClassGameConfiguration>(gameConfiguration.RealmCharacterClasses, restoreGameState); // Composite singleton
        LoadFromConfiguration<RechargeItemScript, RechargeItemScriptGameConfiguration>(gameConfiguration.RechargeItemScripts, restoreGameState);
        LoadFromConfiguration<RenderMessageScript, RenderMessageScriptGameConfiguration>(gameConfiguration.RenderMessageScripts, restoreGameState);
        LoadFromConfiguration<ScriptMonsterSpell, ScriptMonsterSpellGameConfiguration>(gameConfiguration.ScriptMonsterSpells, restoreGameState);
        LoadFromConfiguration<Shopkeeper, ShopkeeperGameConfiguration>(gameConfiguration.Shopkeepers, restoreGameState);
        LoadFromConfiguration<Spell, SpellGameConfiguration>(gameConfiguration.Spells, restoreGameState);
        LoadFromConfiguration<StoreCommand, StoreCommandGameConfiguration>(gameConfiguration.StoreCommands, restoreGameState);
        LoadFromConfiguration<StoreFactory, StoreFactoryGameConfiguration>(gameConfiguration.StoreFactories, restoreGameState);
        LoadFromConfiguration<StringWidget, StringWidgetGameConfiguration>(gameConfiguration.StringWidgets, restoreGameState);
        LoadFromConfiguration<SummonMonsterSpell, SummonMonsterSpellGameConfiguration>(gameConfiguration.SummonMonsterSpells, restoreGameState);
        LoadFromConfiguration<SummonScript, SummonScriptGameConfiguration>(gameConfiguration.SummonScripts, restoreGameState);
        LoadFromConfiguration<SummonWeightedRandom, SummonWeightedRandomGameConfiguration>(gameConfiguration.SummonWeightedRandoms, restoreGameState);
        LoadFromConfiguration<SustenanceScript, SustenanceScriptGameConfiguration>(gameConfiguration.SustenanceScripts, restoreGameState);
        LoadFromConfiguration<SyllableSet, SyllableSetGameConfiguration>(gameConfiguration.SyllableSets, restoreGameState);
        LoadFromConfiguration<Symbol, SymbolGameConfiguration>(gameConfiguration.Symbols, restoreGameState);
        LoadFromConfiguration<LabelWidget, LabelWidgetGameConfiguration>(gameConfiguration.LabelWidgets, restoreGameState);
        LoadFromConfiguration<Talent, TalentGameConfiguration>(gameConfiguration.Talents, restoreGameState);
        LoadFromConfiguration<TeleportSelfScript, TeleportSelfScriptGameConfiguration>(gameConfiguration.TeleportSelfScripts, restoreGameState);        
        LoadFromConfiguration<TextWidget, TextWidgetGameConfiguration>(gameConfiguration.NullableStringsTextAreaWidgets, restoreGameState);
        LoadFromConfiguration<Tile, TileGameConfiguration>(gameConfiguration.Tiles, restoreGameState);
        LoadFromConfiguration<TimerScript, TimerScriptGameConfiguration>(gameConfiguration.TimerScripts, restoreGameState);
        LoadFromConfiguration<TimeWidget, TimeWidgetGameConfiguration>(gameConfiguration.TimeWidgets, restoreGameState);
        LoadFromConfiguration<Town, TownGameConfiguration>(gameConfiguration.Towns, restoreGameState);
        LoadFromConfiguration<Vault, VaultGameConfiguration>(gameConfiguration.Vaults, restoreGameState);
        LoadFromConfiguration<View, ViewGameConfiguration>(gameConfiguration.Views, restoreGameState);
        LoadFromConfiguration<WizardCommand, WizardCommandGameConfiguration>(gameConfiguration.WizardCommands, restoreGameState);

        // Sort the attribute and monster race repositories.
        SortIndex<Attribute>(_attribute => _attribute.Key);
        SortIndex<MonsterRace>(_monsterRace => _monsterRace.LevelFound);

        // Register the unique sequential indexes.  These are the singletons that will be indexed by their index property.  These require an additional registration.
        RegisterUniqueSequentialIndex<Attribute>();
        RegisterUniqueSequentialIndex<MonsterRace>();

        var unboundAbilities = new HashSet<Ability>(Get<Ability>());
        foreach (var binding in gameConfiguration.AbilityAdjustmentBindings)
        {
            Ability ability = Get<Ability>(binding.AbilityBindingKey);
            if (!unboundAbilities.Remove(ability))
                throw new ArgumentException($"Duplicate adjustment bindings for {ability.GetKey}.");
            ability.IncreaseAdjustmentTableBindingKey = binding.IncreaseAdjustmentTableBindingKey;
            ability.DecreaseAdjustmentTableBindingKey = binding.DecreaseAdjustmentTableBindingKey;
        }
        if (unboundAbilities.Count != 0)
            throw new ArgumentException($"Missing adjustment bindings for {string.Join(", ", unboundAbilities.Select(a => a.GetKey))}.");

        #region Binding Phase
        // Bind all of the singletons now.
        foreach (IGetKey singleton in _allSingletonsList)
        {
            // Allow the singleton to bind now.
            singleton.Bind();
        }
        Game.BindAdjustmentTables(gameConfiguration);
        #endregion

        #region Restore Game Phase
        // If we are not restoring, this phase is skipped.
        if (restoreGameState is not null)
        {
            // Bind all of the singletons now.
            foreach (IGetKey singleton in _allSingletonsList)
            {
                // Retrieve the restore game state, if we are restoring; otherwise, we will have null as the restore game state--which is still passed to the singleton Bind method.
                RestoreGameState singletonRestoreGameState = restoreGameState.GetByKey(singleton.GetKey);
                if (singletonRestoreGameState.GameStateBag is ReferenceGameStateBag referenceGameStateBag)
                {
                    GameStateBag? gameStateBag = restoreGameState.GetObjectGameStateBag(referenceGameStateBag.ObjectId);
                    if (gameStateBag is null)
                    {
                        throw new Exception($"An error occured while restoring the {nameof(SingletonRepository)}.  The object#{referenceGameStateBag.ObjectId} '{singleton.GetKey}' was not found in the saved game.");
                    }
                    singletonRestoreGameState = restoreGameState.New(gameStateBag);
                }

                singleton.RestoreGame(singletonRestoreGameState);
            }
        }
        #endregion

        #region Validation Phase
        // Validate wizard commands are not duplicated.
        char[] duplicateKeyChars = Get<WizardCommand>().GroupBy(_wizardCommand => _wizardCommand.KeyChar).Where(_group => _group.Count() > 1).Select(_group => _group.Key).ToArray();
        if (duplicateKeyChars.Length > 0)
        {
            throw new Exception($"Duplicate key characters detected for multiple wizard commands: keystroke '{String.Join("', '", duplicateKeyChars)}'.");
        }

        ValidateMappedSpellScriptsLookupTable();
        ValidateInnateTotalsLookupTable();
        //ValidateJointTable<RaceAbility, Race, Ability>((Race t1, Ability t2) => RaceAbility.GetCompositeKey(t1, t2)); 
        //ValidateJointTable<CharacterClassAbility, BaseCharacterClass, Ability>((BaseCharacterClass t1, Ability t2) => CharacterClassAbility.GetCompositeKey(t1, t2));
        #endregion
    }

    public void FireInitializationComplete()
    {
        #region Initialization Complete Phase
        // Bind all of the singletons now.
        foreach (IGetKey singleton in _allSingletonsList)
        {
            // Allow the singleton to bind now.
            singleton.InitializationComplete();
        }
        #endregion
    }

    /// <summary>
    /// Performs validation of the lookup table for the <see cref="MappedSpellScript"/> entities by performing a cartesian product of spells, their realms, character classes,
    /// experience levels and a boolean success.
    /// </summary>
    /// <exception cref="Exception"></exception>
    private void ValidateMappedSpellScriptsLookupTable()
    {
        // First we need a list of all realms and their spell books because not all spells apply to all realms.
        (Realm Realm, Spell[] Spells)[] realmAndSpellsList = Game.SingletonRepository.Get<Realm>().Select(_realm => (_realm, _realm.SpellBooks.SelectMany(_spellBook => _spellBook.Spells).ToArray())).ToArray();

        // Cross product/enumerate the spells and realms.
        (Spell, Realm)[] allRealmsAndSpells = realmAndSpellsList.SelectMany(_realmAndSpells => _realmAndSpells.Spells.Select(_spell => (_spell, _realmAndSpells.Realm))).ToArray();

        // Produce a list of experience levels to enumerate.  To do this we check all of the minimum and maximum experience levels denoted in the lookup table and then
        // add the minimum level (1) and maximum level (Constants.PyMaxLevel).  Finally, we remove the null values and duplicates. 
        int[] allExperienceLevels = Game.SingletonRepository.Get<MappedSpellScript>().OrderByDescending(_mappedSpellScript => _mappedSpellScript.Rank).ToArray()
            .SelectMany(_mappedSpellScript => new int?[] { _mappedSpellScript.MinimumExperienceLevel, _mappedSpellScript.MaximumExperienceLevel })
            .Concat(new int?[] { 1, Constants.PyMaxLevel })
            .Where(_item => _item.HasValue)
            .Select(_item => _item.GetValueOrDefault())
            .Distinct()
            .ToArray();

        // Now produce a full test mappings list using the Cartesian product; unfortunately at this point, the spell and realms are still represented as a tuple--we will resolve that in a later step.
        ((Spell, Realm), CharacterClass, int, bool)[] allMappingsWithEmbeddedTuple = CartesianProduct.Generate(allRealmsAndSpells, Game.SingletonRepository.Get<CharacterClass>(), allExperienceLevels, new bool[] { true, false }).ToArray();

        // Now we need to cast the result as a single tuple.
        (Spell, Realm, CharacterClass, int, bool)[] allMappingsAsTuples = allMappingsWithEmbeddedTuple.Select((((Spell spell, Realm realm) spellAndRealm, CharacterClass characterClass, int experienceLevel, bool success) _mapping) => (_mapping.spellAndRealm.spell, _mapping.spellAndRealm.realm, _mapping.characterClass, _mapping.experienceLevel, _mapping.success)).ToArray();

        // Now we need to test the mappings.
        foreach (((Spell spell, Realm realm), CharacterClass characterClass, int experienceLevel, bool success) in allMappingsWithEmbeddedTuple)
        {
            // We do not need the return value.
            _ = Game.GetMappedSpellScript(spell, realm, characterClass, experienceLevel, success);
        }
    }

    private void ValidateInnateTotalsLookupTable()
    {
        // Generate a cross reference of all character classes and races.
        (CharacterClass, Race)[] characterClassesAndRaces = CartesianProduct.Generate(Game.SingletonRepository.Get<CharacterClass>(), Game.SingletonRepository.Get<Race>()).ToArray();

        // Test the lookup table for exactly one result for every instance.
        foreach ((CharacterClass characterClass, Race race) in characterClassesAndRaces)
        {
            InnateTotals totals = Game.GetInnateTotals(characterClass, race);
            if (!totals.MaxInnates.Any(value => Game.ClampInnateAbilityScore(value) >= totals.MinimumPrimeAbilityScore))
                throw new InvalidOperationException($"No starting score for {characterClass.GetKey} and {race.GetKey} can meet the prime ability minimum of {totals.MinimumPrimeAbilityScore}.");
        }
    }

    private void SortIndex<T>(Func<T, object> keySelector) where T : class
    {
        string typeName = typeof(T).Name;
        GenericRepository repository = _allGenericRepositoriesDictionary[typeName];
        repository.Sort(keySelector);
    }

    private void ValidateSystemScriptsEnum()
    {
        List<string> missing = new List<string>();
        foreach (string name in Enum.GetNames(typeof(SystemScriptsEnum)))
        {
            IGetKey? singleton = TryGet<IGetKey>(name);
            if (singleton is null)
            { 
                missing.Add(name);
            }
        }
        if (missing.Count > 0)
        {
            throw new Exception($"There is no corresponding system script for the {String.Join(", ", missing)} enum(s).  A system script that implements the {nameof(IGetKey)} is required to be loaded.");
        }
    }
    private void ValidateJointTable<T, T1, T2>(Func<T1, T2, string> GetCompositeKey) where T : class where T1 : class where T2 : class // TODO: WHY CANT THIS BE where T: IGETKEY
    {
        foreach (T1 t1 in Get<T1>())
        {
            foreach (T2 t2 in Get<T2>())
            {
                string compositeKey = GetCompositeKey(t1, t2);
                T t = Get<T>(compositeKey);
            }
        }

    }
    #endregion

    #region Privates
    private Game Game { get; }
    private Dictionary<string, GenericRepository> _allGenericRepositoriesDictionary { get; } = new Dictionary<string, GenericRepository>();

    /// <summary>
    /// Returns a list of all singletons.  This is used to track all of the loaded singletons so that they can be bound quickly and only once.
    /// </summary>
    private List<IGetKey> _allSingletonsList = new List<IGetKey>();

    /// <summary>
    /// Registers a repository to build an index for a specific type of singletons specified by the <typeparamref name="T"/> type parameter.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <exception cref="Exception"></exception>
    private void RegisterIndex<T>()
    {
        string typeName = typeof(T).Name;
        if (_allGenericRepositoriesDictionary.TryGetValue(typeName, out GenericRepository? genericRepository))
        {
            throw new Exception($"The {typeName} repository has already been registered.");
        }
        else
        {
            genericRepository = new GenericRepository();
            _allGenericRepositoriesDictionary.Add(typeName, genericRepository);
        }
    }

    /// <summary>
    /// Registers a <see cref="IUniqueSequentialIndex"/> repository.  The repository is added to the list of indexed repositories and the index is registered for the <typeparamref name="T"/> type parameter.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="repository"></param>
    private void RegisterUniqueSequentialIndex<T>() where T : IUniqueSequentialIndex
    {
        string typeName = typeof(T).Name;
        if (!_allGenericRepositoriesDictionary.TryGetValue(typeName, out GenericRepository? genericRepository))
        {
            throw new Exception($"The {typeName} repository was not registered.");
        }
        T[] indexedSingletons = genericRepository.Get<T>();
        for (int index = 0; index < indexedSingletons.Length; index++)
        {
            IUniqueSequentialIndex indexedSingleton = indexedSingletons[index];
            if (indexedSingleton.Index != -1)
            {
                throw new Exception($"{nameof(IndexSingleton)} has detected an index overwrite condition.");
            }
            indexedSingleton.Index = index;
        }
    }

    /// <summary>
    /// Registers a singleton with all of the repositories by determining all of the interfaces and base classes that the singleton supports and registering the singleton
    /// with each associated repository.
    /// </summary>
    /// <param name="singleton"></param>
    /// <exception cref="Exception"></exception>
    private void IndexSingleton(IGetKey singleton)
    {
        // Add the singleton to the list of singletons so that they can be bound.  Only add the singleton once.
        if (!_allSingletonsList.Contains(singleton))
        {
            _allSingletonsList.Add(singleton);
        }
        else
        {
            throw new Exception($"The singleton {singleton.GetType().Name} has already been registered.  This may be the result of a the json deserialization or a public ctor(Game game) still available for a singleton that no longer supports system loading.");
        }

        // Enumerate all of the interfaces that the singleton implements.
        Type? type = singleton.GetType();
        string name = type.Name;
        List<Type> interfaceTypeNames = new List<Type>();
        interfaceTypeNames.AddRange(type.GetInterfaces());
        while (type != null)
        {
            interfaceTypeNames.Add(type);
            type = type.BaseType;
        }

        // Place the singleton into the respective dictionary repositories for each interface.
        foreach (Type interfaceType in interfaceTypeNames)
        {
            string typeName = interfaceType.Name;

            // Check to see if there is a repository that is registered for this type.  There is none; we simple ignore this interface.
            if (_allGenericRepositoriesDictionary.TryGetValue(typeName, out GenericRepository? genericRepository))
            {
                string? key = singleton.GetKey;
                if (key is null)
                {
                    throw new Exception($"The singleton {singleton.GetType().Name} has a null key value.  This may be the result of a the json deserialization or a public ctor(Game game) still available for a singleton that no longer supports system loading.");
                }

                // If the singleton hasn't been registered, register it now.  The singleton may belong to many repositories.
                if (!genericRepository.Dictionary.TryGetValue(key, out object? existing))
                {
                    genericRepository.Add(key, singleton);
                }
            }
        }
    }

    private void LoadAllAssemblyTypes<T>(RestoreGameState? restoreGameState) // TODO: WHY CANT THIS BE where T: IGETKEY
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        Type[] types = assembly.GetTypes();
        foreach (Type type in types)
        {
            // Ensure the type is not abstract and inherits the IGetKey interface.
            // TODO: No test for IGetKey is done
            if (!type.IsAbstract && typeof(IGetKey).IsAssignableFrom(type) && typeof(T).IsAssignableFrom(type))
            {
                // Ensure it only has one private constructor.
                // TODO: The one private constructor needs to be tested properly.
                ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance);
                if (constructors.Length == 1)
                {
                    // We will only instantiate the singleton, if we are storing it.
                    try
                    {
                        IGetKey singleton = (IGetKey)constructors[0].Invoke(new object[] { Game });
                        IndexSingleton(singleton);

                        // If we are restoring a game, we need to restore and track the singleton.
                        if (restoreGameState is not null)
                        {
                            TrackSingleton(restoreGameState, singleton);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"An error occurred instantiating the {type.Name} .Core internal singleton '{ex.Message}'.  Check to ensure the constructor is private(Game game).");
                    }
                }
            }
        }
    }

    /// <summary>
    /// Track a singleton during the load phase of the restore process.  If a game is being restored, singletons undergo the load phase and need to be tracked so that other objects can reference them and they can 
    /// undergo the bind phase afterwards.
    /// </summary>
    /// <param name="restoreGameState"></param>
    /// <param name="singleton"></param>
    /// <exception cref="Exception"></exception>
    private void TrackSingleton(RestoreGameState restoreGameState, IGetKey singleton)
    {
        // Find the matching singleton in the restore game state and ensure it is an object game state bag so that we have an object ID that we can track.
        RestoreGameState singletonRestoreGameState = restoreGameState.GetByKey(singleton.GetKey);
        
        // Track the object without the game state bag, since the reference game state bag is only used to track the object id for references to singletons that are stored in the object game state bag.
        int objectId = singletonRestoreGameState.GetObjectId();
        restoreGameState.TrackObject(objectId, singleton);
    }

    private void LoadFromConfiguration<T, TConfiguration>(TConfiguration[]? entityConfigurations, RestoreGameState? restoreGameState) where T : IGetKey where TConfiguration : notnull
    {
        // For persistence validation, we need to ensure the type T implements IToJson.
        if (!typeof(IToJson).IsAssignableFrom(typeof(T)))
        {
            throw new Exception($"The type {typeof(T).Name} does not implement {nameof(IToJson)} to support the persistence for {nameof(GameConfiguration)}.");
        }

        // Register the repository with persistence.
        RegisterIndex<T>();

        string typeName = typeof(T).Name;
        if (entityConfigurations is not null)
        {
            ConstructorInfo? constructor = typeof(T).GetConstructors(BindingFlags.Public | BindingFlags.Instance)
                .SingleOrDefault(_constructor =>
                {
                    ParameterInfo[] parameters = _constructor.GetParameters();
                    return parameters.Length == 2 && parameters[0].ParameterType == typeof(Game) && parameters[1].ParameterType == typeof(TConfiguration);
                });
            if (constructor is null)
            {
                throw new Exception($"Cannot find constructor for configuration singleton {typeof(T).Name}.  Configuration signletons expecting a public {typeof(T).Name}(Game, {typeof(TConfiguration).Name}) constructor.  Ensure the class is not abstract and that the constructor is public.");
            }


            foreach (TConfiguration entityConfiguration in entityConfigurations)
            {
                // We need to convert from the GameConfiguration object to the entity object.  Create the generic object
                T singleton = (T)constructor.Invoke(new object[] { Game, entityConfiguration });
                IndexSingleton(singleton);

                // If we are restoring a game, we need to track the singleton we created here is phase 1 of the load with the object id.
                if (restoreGameState is not null)
                {
                    TrackSingleton(restoreGameState, singleton);
                }
            }
        }
    }
    #endregion
}
