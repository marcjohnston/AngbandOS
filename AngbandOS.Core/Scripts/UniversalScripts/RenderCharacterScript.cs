// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class RenderCharacterScript : UniversalScript
{
    private RenderCharacterScript(Game game) : base(game) { }

    /// <summary>
    /// Display the player's entire character sheet.
    /// </summary>
    public override void ExecuteScript()
    {
        Game.Screen.Clear(0);
        VerifyKnownAttributeSet();
        DisplayPlayerTop();
        DisplayPlayerHistory();
        DisplayPlayerAbilityScoresWithEffects();
        DisplayPlayerAbilityScoresWithModifiers();
        DisplayPlayerEssentials();
        DisplayPlayerSkills();
    }

    /// <summary>Builds the character sheet row in display order from the features assigned to this ability.</summary>
    /// <param name="ability">The ability whose effective score is shown on this row.</param>
    /// <returns>Comma-separated bonuses. The window clips the completed text at the right edge.</returns>
    private string AbilitySummary(Ability ability)
    {
        List<string> bonuses = new();

        if (Game.PriceAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"{Game.PriceAdjustment}% prices");
        if (Game.HealthAbilityAndAdjustmentTable.Ability == ability)
        {
            int hits = Game.HealthAdjustment;
            bonuses.Add(hits == -1 ? "-0.5 HP/lvl" : hits % 2 == 0
                ? $"{hits / 2:+0;-0;+0} HP/lvl"
                : $"{hits / 2:+0;-0;+0}.5 HP/lvl");
        }
        if (Game.RecoverySpeedAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"x{Game.RecoverySpeedAdjustment + 1} recovery");
        if (Game.PrimaryAttackAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"{Game.PrimaryAttackAdjustment:+0;-0;+0} to hit");
        if (Game.PrimaryDisarmAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"{Game.PrimaryDisarmAdjustment:+0;-0;+0}% disarm");
        if (Game.ArmorClassAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"{Game.ArmorClassAdjustment:+0;-0;+0} AC");
        if (Game.TheftAvoidanceAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"{Game.TheftAvoidanceAdjustment}% anti-theft");
        if (Game.UseDeviceAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"{Game.UseDeviceAdjustment:+0;-0;+0} device");
        if (Game.SecondaryDisarmAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"{Game.SecondaryDisarmAdjustment:+0;-0;+0}% disarm");
        if (Game.SecondaryAttackAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"{Game.SecondaryAttackAdjustment:+0;-0;+0} to hit");
        if (Game.DamageAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"{Game.DamageAdjustment:+0;-0;+0} damage");
        if (Game.CarryingCapacityAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"carry {Game.CarryingCapacityAdjustment * 5}lb");
        if (Game.MaxWeaponWeightAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"wield {Game.MaxWeaponWeightAdjustment}lb");
        if (Game.DiggingAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"{Game.DiggingAdjustment}% digging");
        if (Game.SavingThrowAbilityAndAdjustmentTable.Ability == ability)
            bonuses.Add($"{Game.SavingThrowAdjustment:+0;-0;+0} save");

        CharacterClass characterClass = Game.CharacterClass;
        if (characterClass.RenderSpellBonuses)
        {
            if (characterClass.ManaAbilityAndAdjustmentTable.Ability == ability)
            {
                int mana = characterClass.ManaAdjustment;
                bonuses.Add(mana % 2 == 0 ? $"{mana / 2} SP/lvl" : $"{mana / 2}.5 SP/lvl");
            }
            if (characterClass.RenderSpellsPerLevel && characterClass.HalfSpellsPerLevelAbilityAndAdjustmentTable.Ability == ability)
            {
                int spells = characterClass.HalfSpellsPerLevelAdjustment;
                bonuses.Add(spells == 2 ? "1 spell/lvl" : spells % 2 == 0
                    ? $"{spells / 2} spells/lvl"
                    : $"{spells / 2}.5 spells/lvl");
            }
            if (characterClass.RenderMinFail && characterClass.MinimumSpellFailureAbilityAndAdjustmentTable.Ability == ability)
                bonuses.Add($"{characterClass.MinimumSpellFailureAdjustment}% min fail");
        }
        return string.Join(", ", bonuses);
    }

    /// <summary>
    /// Verifies that KnownAttributeSet preserves the existing equipment values for attributes
    /// whose unknown-item merge policy matches the current character-screen behavior.
    /// </summary>
    private void VerifyKnownAttributeSet()
    {
        // These attributes remain visible from unknown equipment, so the new set must match all equipment.
        VerifyKnownAttribute(nameof(BonusCharismaAttribute), Game.EquipmentAttributeSet, Game.KnownAttributeSet);
        VerifyKnownAttribute(nameof(BonusConstitutionAttribute), Game.EquipmentAttributeSet, Game.KnownAttributeSet);
        VerifyKnownAttribute(nameof(BonusDexterityAttribute), Game.EquipmentAttributeSet, Game.KnownAttributeSet);
        VerifyKnownAttribute(nameof(BonusIntelligenceAttribute), Game.EquipmentAttributeSet, Game.KnownAttributeSet);
        VerifyKnownAttribute(nameof(BonusStrengthAttribute), Game.EquipmentAttributeSet, Game.KnownAttributeSet);
        VerifyKnownAttribute(nameof(BonusWisdomAttribute), Game.EquipmentAttributeSet, Game.KnownAttributeSet);

        // These attributes are hidden on unknown equipment, so the new set must match known equipment only.
        VerifyKnownAttribute(nameof(MeleeToHitAttribute), Game.KnownEquipmentAttributeSet, Game.KnownAttributeSet);
        VerifyKnownAttribute(nameof(ToDamageAttribute), Game.KnownEquipmentAttributeSet, Game.KnownAttributeSet);
        VerifyKnownAttribute(nameof(BonusArmorClassAttribute), Game.KnownEquipmentAttributeSet, Game.KnownAttributeSet);
    }

    private void VerifyKnownAttribute(string attributeName, ReadOnlyAttributeSet existingAttributeSet, ReadOnlyAttributeSet knownAttributeSet)
    {
        int existingValue = existingAttributeSet.GetInt(attributeName);
        int knownValue = knownAttributeSet.GetInt(attributeName);
        if (existingValue != knownValue)
        {
            throw new InvalidOperationException($"Known attribute verification failed for {attributeName}. Existing value: {existingValue}; KnownAttributeSet value: {knownValue}.");
        }
    }

    /// <summary>
    /// Display the player's ability scores including any bonuses or penalties these scores give them
    /// </summary>
    private void DisplayPlayerAbilityScoresWithEffects()
    {
        // Loop through the scores
        int i = 0;
        foreach (Ability ability in Game.SingletonRepository.Get<Ability>())
        {
            string buf;
            // If they've been drained, make them visually distinct
            if (ability.Innate < ability.InnateMax)
            {
                Game.Screen.Print(ColorEnum.Blue, ability.Name.ToLower(), 14 + i, 1);
                int value = ability.Adjusted;
                buf = Game.FormatAbilityScore(value);
                Game.Screen.Print(ColorEnum.Grey, buf, 14 + i, 6);
                buf = AbilitySummary(ability);
                Game.Screen.Print(ColorEnum.Grey, buf, i + 14, 13);
            }
            else
            {
                Game.Screen.Print(ColorEnum.Blue, ability.Name, 14 + i, 1);
                buf = Game.FormatAbilityScore(ability.Adjusted);
                Game.Screen.Print(ColorEnum.Green, buf, 14 + i, 6);
                buf = AbilitySummary(ability);
                Game.Screen.Print(ColorEnum.Green, buf, i + 14, 13);
            }
            i++;
        }
    }

    private void ShowBonus(bool hasSustain, bool hasStat, int bonusValue, int row, int col)
    {
        if (hasSustain)
        {
            // Sustains show a green 's'
            Game.Screen.Print(ColorEnum.Green, "s", row, col);
        }
        else if (hasStat)
        {
            // Show stat
            if (bonusValue <= -10)
            {
                // Max display for negative value
                Game.Screen.Print(ColorEnum.Red, "*", row, col);
            }
            else if (bonusValue < 0)
            {
                // Display negative value
                Game.Screen.Print(ColorEnum.Red, (char)('0' - (char)bonusValue), row, col);
            }
            else if (bonusValue >= 10)
            {
                // Display max 
                Game.Screen.Print(ColorEnum.Green, "*", row, col);
            }
            else if (bonusValue > 0)
            {
                // Display positive value
                Game.Screen.Print(ColorEnum.Green, (char)('0' + (char)bonusValue), row, col);
            }
        }
        else
        {
            // Display neutral
            Game.Screen.Print(ColorEnum.Grey, ".", row, col);
        }
    }

    private void RenderAbilityInnateAndBonus(Ability ability, int raceBonus, int characterClassBonus, int equipmentBonus, int y, int x)
    {
        // Print each of the scores and bonuses
        Game.Screen.Print(ColorEnum.Blue, ability.Name, y, x);
        Game.Screen.Print(ColorEnum.Purple, Game.FormatAbilityScore(ability.InnateMax), y, x + 4);
        Game.Screen.Print(ColorEnum.Brown, raceBonus.ToString("+0;-0;+0").PadLeft(3), y, x + 13);
        Game.Screen.Print(ColorEnum.Brown, characterClassBonus.ToString("+0;-0;+0").PadLeft(3), y, x + 19);
        Game.Screen.Print(ColorEnum.Brown, equipmentBonus.ToString("+0;-0;+0").PadLeft(3), y, x + 24);
        Game.Screen.Print(ColorEnum.Green, Game.FormatAbilityScore(ability.AdjustedMax), y, x + 27);
        if (ability.Adjusted < ability.AdjustedMax)
        {
            Game.Screen.Print(ColorEnum.Red, Game.FormatAbilityScore(ability.Adjusted), y, x + 35);
        }
    }

    /// <summary>
    /// Display the ability scores including details of any modifiers to them
    /// </summary>
    private void DisplayPlayerAbilityScoresWithModifiers()
    {
        const int statCol = 1;
        const int row = 22;
        Game.Screen.Print(ColorEnum.Purple, "Initial", row - 1, statCol + 5);
        Game.Screen.Print(ColorEnum.Brown, "Race Class Mods", row - 1, statCol + 13);
        Game.Screen.Print(ColorEnum.Green, "Actual", row - 1, statCol + 29);
        Game.Screen.Print(ColorEnum.Red, "Reduced", row - 1, statCol + 36);

        // Render the ability scores
        ReadOnlyAttributeSet characterClassAttributeSet = Game.CharacterClass.GetEffectiveAttributeSet();
        ReadOnlyAttributeSet raceAttributeSet = Game.Race.GetEffectiveAttributeSet();
        RenderAbilityInnateAndBonus(
            Game.SingletonRepository.Get<Ability>(nameof(CharismaAbility)), 
            raceAttributeSet.GetInt(nameof(BonusCharismaAttribute)),
            characterClassAttributeSet.GetInt(nameof(BonusCharismaAttribute)),
            Game.EquipmentAttributeSet.GetInt(nameof(BonusCharismaAttribute)),
            row + 0, statCol);
        RenderAbilityInnateAndBonus(
            Game.SingletonRepository.Get<Ability>(nameof(ConstitutionAbility)),
            raceAttributeSet.GetInt(nameof(BonusConstitutionAttribute)),
            characterClassAttributeSet.GetInt(nameof(BonusConstitutionAttribute)),
            Game.EquipmentAttributeSet.GetInt(nameof(BonusConstitutionAttribute)),
            row + 1, statCol);
        RenderAbilityInnateAndBonus(
            Game.SingletonRepository.Get<Ability>(nameof(DexterityAbility)),
            raceAttributeSet.GetInt(nameof(BonusDexterityAttribute)),
            characterClassAttributeSet.GetInt(nameof(BonusDexterityAttribute)),
            Game.EquipmentAttributeSet.GetInt(nameof(BonusDexterityAttribute)),
            row + 2, statCol);
        RenderAbilityInnateAndBonus(
            Game.SingletonRepository.Get<Ability>(nameof(IntelligenceAbility)),
            raceAttributeSet.GetInt(nameof(BonusIntelligenceAttribute)),
            characterClassAttributeSet.GetInt(nameof(BonusIntelligenceAttribute)),
            Game.EquipmentAttributeSet.GetInt(nameof(BonusIntelligenceAttribute)),
            row + 3, statCol);
        RenderAbilityInnateAndBonus(
            Game.SingletonRepository.Get<Ability>(nameof(StrengthAbility)),
            raceAttributeSet.GetInt(nameof(BonusStrengthAttribute)),
            characterClassAttributeSet.GetInt(nameof(BonusStrengthAttribute)),
            Game.EquipmentAttributeSet.GetInt(nameof(BonusStrengthAttribute)),
            row + 4, statCol);
        RenderAbilityInnateAndBonus(
            Game.SingletonRepository.Get<Ability>(nameof(WisdomAbility)),
            raceAttributeSet.GetInt(nameof(BonusWisdomAttribute)),
            characterClassAttributeSet.GetInt(nameof(BonusWisdomAttribute)),
            Game.EquipmentAttributeSet.GetInt(nameof(BonusWisdomAttribute)),
            row + 5, statCol);

        // Print the bonuses for each score and each item we have
        int col = statCol + 44;
        Game.Screen.Print(ColorEnum.Blue, "abcdefghijklm@", row - 1, col);
        Game.Screen.Print(ColorEnum.Blue, "Modifications", row + 6, col);
        foreach (EquipmentInventoryContainer equipmentInventoryContainer in Game.SingletonRepository.Get<EquipmentInventoryContainer>())
        {
            foreach (int inventorySlotIndex in equipmentInventoryContainer.InventorySlots)
            {
                Item? item = Game.GetInventoryItem(inventorySlotIndex);
                if (item == null)
                {
                    ShowBonus(false, false, 0, row + 0, col);
                    ShowBonus(false, false, 0, row + 1, col);
                    ShowBonus(false, false, 0, row + 2, col);
                    ShowBonus(false, false, 0, row + 3, col);
                    ShowBonus(false, false, 0, row + 4, col);
                    ShowBonus(false, false, 0, row + 5, col);
                }
                else
                {
                    // Only extract known bonuses, not full bonuses
                    ReadOnlyAttributeSet itemAttributeSet = item.ObjectFlagsKnown();
                    ShowBonus(itemAttributeSet.GetBool(nameof(SustChaAttribute)), itemAttributeSet.GetInt(nameof(BonusCharismaAttribute)) > 0, item.EffectiveAttributeSet.Charisma, row + 0, col);
                    ShowBonus(itemAttributeSet.GetBool(nameof(SustConAttribute)), itemAttributeSet.GetInt(nameof(BonusConstitutionAttribute)) > 0, item.EffectiveAttributeSet.Constitution, row + 1, col);
                    ShowBonus(itemAttributeSet.GetBool(nameof(SustDexAttribute)), itemAttributeSet.GetInt(nameof(BonusDexterityAttribute)) > 0, item.EffectiveAttributeSet.Dexterity, row + 2, col);
                    ShowBonus(itemAttributeSet.GetBool(nameof(SustIntAttribute)), itemAttributeSet.GetInt(nameof(BonusIntelligenceAttribute)) > 0, item.EffectiveAttributeSet.Intelligence, row + 3, col);
                    ShowBonus(itemAttributeSet.GetBool(nameof(SustStrAttribute)), itemAttributeSet.GetInt(nameof(BonusStrengthAttribute)) > 0, item.EffectiveAttributeSet.Strength, row + 4, col);
                    ShowBonus(itemAttributeSet.GetBool(nameof(SustWisAttribute)), itemAttributeSet.GetInt(nameof(BonusWisdomAttribute)) > 0, item.EffectiveAttributeSet.Wisdom, row + 5, col);
                }
                col++;
            }
        }

        ReadOnlyAttributeSet mutationsAttributeSet = Game.GetMutationsAttributeSet();
        DisplayPlayerStatWithModification(mutationsAttributeSet.GetInt(nameof(BonusCharismaAttribute)), mutationsAttributeSet.GetBool(nameof(SustChaAttribute)), row + 0, col);
        DisplayPlayerStatWithModification(mutationsAttributeSet.GetInt(nameof(BonusConstitutionAttribute)), mutationsAttributeSet.GetBool(nameof(SustConAttribute)), row + 1, col);
        DisplayPlayerStatWithModification(mutationsAttributeSet.GetInt(nameof(BonusDexterityAttribute)), mutationsAttributeSet.GetBool(nameof(SustDexAttribute)), row + 2, col);
        DisplayPlayerStatWithModification(mutationsAttributeSet.GetInt(nameof(BonusIntelligenceAttribute)), mutationsAttributeSet.GetBool(nameof(SustIntAttribute)), row + 3, col);
        DisplayPlayerStatWithModification(mutationsAttributeSet.GetInt(nameof(BonusStrengthAttribute)), mutationsAttributeSet.GetBool(nameof(SustStrAttribute)), row + 4, col);
        DisplayPlayerStatWithModification(mutationsAttributeSet.GetInt(nameof(BonusWisdomAttribute)), mutationsAttributeSet.GetBool(nameof(SustWisAttribute)), row + 5, col);
    }

    private void DisplayPlayerStatWithModification(int bonusValue, bool hasSustain, int row, int col)
    {
        ColorEnum a = ColorEnum.Grey;
        char c = '.';
        if (hasSustain)
        {
            a = ColorEnum.Green;
            c = 's';
        }
        else if (bonusValue != 0)
        {
            c = '*';
            if (bonusValue > 0)
            {
                a = ColorEnum.Green;
                if (bonusValue < 10)
                {
                    c = (char)('0' + (char)bonusValue);
                }
            }
            if (bonusValue < 0)
            {
                a = ColorEnum.Red;
                if (bonusValue < 10)
                {
                    c = (char)('0' - (char)bonusValue);
                }
            }
        }
        Game.Screen.Print(a, c, row, col);
    }

    /// <summary>
    /// Display essential player information such as level, experience, gold, health, mana
    /// </summary>
    private void DisplayPlayerEssentials()
    {
        int showTohit = Game.Bonuses.DisplayedAttackBonus;
        int showTodam = Game.Bonuses.DisplayedDamageBonus;
        MeleeWeaponEquipmentInventoryContainer meeleeWeaponInventorySlot = (MeleeWeaponEquipmentInventoryContainer)Game.SingletonRepository.Get<InventoryContainer>(nameof(MeleeWeaponEquipmentInventoryContainer));
        Item? item = Game.GetInventoryItem(meeleeWeaponInventorySlot.WeightedRandom.ChooseOrDefault());
        // Only show bonuses if we know them
        if (item != null && item.IsKnown())
        {
            showTohit += item.EffectiveAttributeSet.MeleeToHit;
            showTodam += item.EffectiveAttributeSet.ToDamage;
        }
        // Print some basics
        PrintBonus("+ To Hit    ", showTohit, 30, 1, ColorEnum.Brown);
        PrintBonus("+ To Damage ", showTodam, 31, 1, ColorEnum.Brown);
        PrintBonus("+ To AC     ", Game.KnownBonusArmorClass, 32, 1, ColorEnum.Brown);
        PrintShortScore("  Base AC   ", Game.PlayerAttributeSet.GetInt(nameof(BaseArmorClassAttribute)), 33, 1, ColorEnum.Brown);
        PrintShortScore("Level      ", Game.ExperienceLevel.Value, 30, 28, ColorEnum.Green);
        PrintLongScore("Experience ", Game.ExperiencePoints.Value, 31, 28,
            Game.ExperiencePoints.Value >= Game.MaxExperienceGained.Value ? ColorEnum.Green : ColorEnum.Red);
        PrintLongScore("Max Exp    ", Game.MaxExperienceGained.Value, 32, 28, ColorEnum.Green);
        // If we're max level we don't have any experience to advance
        if (Game.ExperienceLevel.Value >= Constants.PyMaxLevel)
        {
            Game.Screen.Print(ColorEnum.Blue, "Exp to Adv.", 33, 28);
            Game.Screen.Print(ColorEnum.Green, "    *****", 33, 28 + 11);
        }
        else
        {
            PrintLongScore("Exp to Adv.", (int)(Game.RequiredExperiencePerLevel[Game.ExperienceLevel.Value - 1] * Game.ExperienceMultiplier.Value / 100L), 33, 28,
                ColorEnum.Green);
        }
        PrintLongScore("Exp Factor ", Game.ExperienceMultiplier.Value, 34, 28, ColorEnum.Green);
        PrintShortScore("Max Hit Points ", Game.MaxHealth.Value, 30, 52, ColorEnum.Green);
        if (Game.Health.Value >= Game.MaxHealth.Value)
        {
            PrintShortScore("Cur Hit Points ", Game.Health.Value, 31, 52, ColorEnum.Green);
        }
        else if (Game.Health.Value > Game.MaxHealth.Value * Constants.HitpointWarn / 10)
        {
            PrintShortScore("Cur Hit Points ", Game.Health.Value, 31, 52, ColorEnum.BrightYellow);
        }
        else
        {
            PrintShortScore("Cur Hit Points ", Game.Health.Value, 31, 52, ColorEnum.BrightRed);
        }
        PrintShortScore("Max SP (Mana)  ", Game.MaxMana.Value, 32, 52, ColorEnum.Green);
        if (Game.Mana.Value >= Game.MaxMana.Value)
        {
            PrintShortScore("Cur SP (Mana)  ", Game.Mana.Value, 33, 52, ColorEnum.Green);
        }
        else if (Game.Mana.Value > Game.MaxMana.Value * Constants.HitpointWarn / 10)
        {
            PrintShortScore("Cur SP (Mana)  ", Game.Mana.Value, 33, 52, ColorEnum.BrightYellow);
        }
        else
        {
            PrintShortScore("Cur SP (Mana)  ", Game.Mana.Value, 33, 52, ColorEnum.BrightRed);
        }
        PrintLongScore("Gold           ", Game.Gold.Value, 34, 52, ColorEnum.Green);
    }

    /// <summary>
    /// Display the player's character history
    /// </summary>
    private void DisplayPlayerHistory()
    {
        for (int i = 0; i < 4; i++)
        {
            Game.Screen.Print(ColorEnum.Brown, Game.History[i], i + 9, 10);
        }
    }

    /// <summary>
    /// Display ther player's skills
    /// </summary>
    private void DisplayPlayerSkills()
    {
        MeleeWeaponEquipmentInventoryContainer meeleeWeaponInventorySlot = (MeleeWeaponEquipmentInventoryContainer)Game.SingletonRepository.Get<InventoryContainer>(nameof(MeleeWeaponEquipmentInventoryContainer));
        int index = meeleeWeaponInventorySlot.WeightedRandom.ChooseOrDefault();
        Item? meeleeItem = Game.GetInventoryItem(index);

        int dambonus = Game.Bonuses.DisplayedDamageBonus;
        // Only include weapon damage if the player knows what it is
        int damdice = 0;
        int damsides = 0;
        int fighting = Game.SkillMelee + (Game.Bonuses.AttackBonus * Game.ToHitBonusMultipler);
        if (meeleeItem != null)
        {
            fighting += meeleeItem.EffectiveAttributeSet.MeleeToHit * Game.ToHitBonusMultipler;
            damdice += meeleeItem.EffectiveAttributeSet.DamageDice;
            damsides += meeleeItem.EffectiveAttributeSet.DiceSides;

            if (meeleeItem.IsKnown())
            {
                dambonus += meeleeItem.EffectiveAttributeSet.ToDamage;
            }
        }

        RangedWeaponEquipmentInventoryContainer rangedWeaponInventorySlot = (RangedWeaponEquipmentInventoryContainer)Game.SingletonRepository.Get<InventoryContainer>(nameof(RangedWeaponEquipmentInventoryContainer));
        Item? rangedItem = Game.GetInventoryItem(rangedWeaponInventorySlot.WeightedRandom.ChooseOrDefault());
        int rangedToHit = Game.GetRangedToHit(rangedItem);
        int attacksPerRound = Game.MeleeAttacksPerRound;
        int disarmTraps = Game.ComputedDisarmTraps;
        int savingThrow = Game.SkillSavingThrow;
        int stealth = Game.SkillStealth;

        int perception = Game.PlayerAttributeSet.GetInt(nameof(PerceptionAttribute));
        int search = Game.PlayerAttributeSet.GetInt(nameof(SearchAttribute));
        Game.Screen.Print(ColorEnum.Blue, "Fighting    :", 36, 1);
        PrintCategorizedNumber(fighting, 12, 36, 15);
        Game.Screen.Print(ColorEnum.Blue, "Shooting    :", 37, 1);
        PrintCategorizedNumber(rangedToHit, 12, 37, 15);
        Game.Screen.Print(ColorEnum.Blue, "Saving Throw:", 38, 1);
        PrintCategorizedNumber(savingThrow, 6, 38, 15);
        Game.Screen.Print(ColorEnum.Blue, "Stealth     :", 39, 1);
        PrintCategorizedNumber(stealth, 1, 39, 15);
        Game.Screen.Print(ColorEnum.Blue, "Perception  :", 36, 28);
        PrintCategorizedNumber(perception, 6, 36, 42);
        Game.Screen.Print(ColorEnum.Blue, "Searching   :", 37, 28);
        PrintCategorizedNumber(search, 6, 37, 42);
        Game.Screen.Print(ColorEnum.Blue, "Disarming   :", 38, 28);
        PrintCategorizedNumber(disarmTraps, 8, 38, 42);
        Game.Screen.Print(ColorEnum.Blue, "Magic Device:", 39, 28);
        PrintCategorizedNumber(Game.UseDevice, 6, 39, 42);
        Game.Screen.Print(ColorEnum.Blue, "Blows/Action:", 36, 55);
        Game.Screen.Print(ColorEnum.Green, $"{Game.MeleeAttacksPerRound}", 36, 69);
        Game.Screen.Print(ColorEnum.Blue, "Tot.Dmg./Act:", 37, 55);
        // Work out damage per action
        var buf = string.Empty;
        if (damdice == 0 || damsides == 0)
        {
            buf = dambonus <= 0 ? "nil!" : $"{attacksPerRound * dambonus}";
        }
        else
        {
            buf = dambonus == 0
                ? $"{attacksPerRound * damdice}d{damsides}"
                : $"{attacksPerRound * damdice}d{damsides}{attacksPerRound * dambonus:+0;-0;+0}";
        }
        Game.Screen.Print(ColorEnum.Green, buf, 37, 69);
        Game.Screen.Print(ColorEnum.Blue, "Shots/Action:", 38, 55);
        Game.Screen.Print(ColorEnum.Green, $"{Game.MissileAttacksPerRound}", 38, 69);
        Game.Screen.Print(ColorEnum.Blue, "Infra-Vision:", 39, 55);
        Game.Screen.Print(ColorEnum.Green, $"{Game.InfraVisionRange * 10} feet", 39, 69);
    }

    /// <summary>
    /// Display the top panel of the character sheet with name, race, age, and so forth
    /// </summary>
    private void DisplayPlayerTop()
    {
        Game.Screen.Print(ColorEnum.Blue, "Name        :", 2, 1);
        Game.Screen.Print(ColorEnum.Blue, "Gender      :", 3, 1);
        Game.Screen.Print(ColorEnum.Blue, "Race        :", 4, 1);
        Game.Screen.Print(ColorEnum.Blue, "Class       :", 5, 1);
        if (Game.CanCastSpells)
        {
            Game.Screen.Print(ColorEnum.Blue, "Magic       :", 6, 1);
        }
        Game.Screen.Print(ColorEnum.Brown, Game.PlayerName.Value, 2, 15);
        Game.Screen.Print(ColorEnum.Brown, Game.Gender.Title, 3, 15);
        Game.Screen.Print(ColorEnum.Brown, Game.Race.Title, 4, 15);
        Game.Screen.Print(ColorEnum.Brown, Game.CharacterClass.ClassSubName(Game.PrimaryRealm), 5, 15);
        // Only print realms if we have them
        if (Game.PrimaryRealm != null)
        {
            string realmBuff = Game.RealmNames(Game.PrimaryRealm, Game.SecondaryRealm);
            Game.Screen.Print(ColorEnum.Brown, realmBuff, 6, 15);
        }
        // Fanatics and Cultists get a patron
        if (Game.CharacterClass.HasPatron)
        {
            Game.Screen.Print(ColorEnum.Blue, "Patron      :", 7, 1);
            Game.Screen.Print(ColorEnum.Brown, Game.GooPatron.LongName, 7, 15);
        }
        // Priests get a deity
        if (Game.God != null)
        {
            Game.Screen.Print(ColorEnum.Blue, "Deity       :", 7, 1);
            Game.Screen.Print(ColorEnum.Brown, Game.God.LongName, 7, 15);
        }
        Game.Screen.Print(ColorEnum.Blue, "Birthday", 2, 32);
        string dateBuff = Game.BirthdayText.PadLeft(8);
        Game.Screen.Print(ColorEnum.Brown, dateBuff, 2, 46);
        PrintShortScore("Age          ", Game.Age, 3, 32, ColorEnum.Brown);
        PrintShortScore("Height       ", Game.Height, 4, 32, ColorEnum.Brown);
        PrintShortScore("Weight       ", Game.Weight, 5, 32, ColorEnum.Brown);
        PrintShortScore("Social Class ", Game.SocialClass, 6, 32, ColorEnum.Brown);
        int i = 0;
        // Print a quick summary of ability scores, but no detail
        foreach (Ability ability in Game.SingletonRepository.Get<Ability>())
        {
            string buf;
            if (ability.Innate < ability.InnateMax)
            {
                Game.Screen.Print(ColorEnum.Blue, ability.Name.ToLower(), 2 + i, 61);
                int value = ability.Adjusted;
                buf = Game.FormatAbilityScore(value);
                Game.Screen.Print(ColorEnum.Red, buf, 2 + i, 66);
                value = ability.AdjustedMax;
                buf = Game.FormatAbilityScore(value);
                Game.Screen.Print(ColorEnum.Green, buf, 2 + i, 73);
            }
            else
            {
                Game.Screen.Print(ColorEnum.Blue, ability.Name, 2 + i, 61);
                buf = Game.FormatAbilityScore(ability.Adjusted);
                Game.Screen.Print(ColorEnum.Green, buf, 2 + i, 66);
            }
            i++;
        }
    }

    /// <summary>
    /// Print a number with a title, with a plus or minus sign
    /// </summary>
    /// <param name="title"> The title to put with the number </param>
    /// <param name="number"> The number </param>
    /// <param name="row"> The row on which to print </param>
    /// <param name="col"> The column in which to start printing </param>
    /// <param name="color"> The color in which to print the number </param>
    private void PrintBonus(string header, int num, int row, int col, ColorEnum color)
    {
        int len = header.Length;
        Game.Screen.Print(ColorEnum.Blue, header, row, col);
        Game.Screen.Print(ColorEnum.Blue, "   ", row, col + len);
        string outVal = num.ToString("+0;-0;0").PadLeft(6);
        Game.Screen.Print(color, outVal, row, col + len + 3);
    }

    /// <summary>
    /// Use a scale to divide a score into categories to show how good the score is
    /// </summary>
    /// <param name="score"> The score to be displayed </param>
    /// <param name="divider"> The divider for categories </param>
    /// <param name="screenRow"> The row at which to print the text </param>
    /// <param name="screenCol"> The column at which to print the text </param>
    private void PrintCategorizedNumber(int score, int divider, int screenRow, int screenCol)
    {
        if (divider <= 0)
        {
            divider = 1;
        }
        ColorEnum color;
        string text;
        var scoreString = (score.ToString() + "%").PadLeft(4);
        if (score < 0)
        {
            color = ColorEnum.Black;
            text = $"Awful {score}%";
        }
        else
        {
            switch (score / divider)
            {
                case 0:
                case 1:
                    {
                        color = ColorEnum.Red;
                        text = $"Bad     {scoreString}";
                        break;
                    }
                case 2:
                    {
                        color = ColorEnum.BrightRed;
                        text = $"Poor    {scoreString}";
                        break;
                    }
                case 3:
                case 4:
                    {
                        color = ColorEnum.Pink;
                        text = $"Medium  {scoreString}";
                        break;
                    }
                case 5:
                    {
                        color = ColorEnum.Orange;
                        text = $"Fair    {scoreString}";
                        break;
                    }
                case 6:
                    {
                        color = ColorEnum.BrightYellow;
                        text = $"Good    {scoreString}";
                        break;
                    }
                case 7:
                case 8:
                    {
                        color = ColorEnum.Green;
                        text = $"Great   {scoreString}";
                        break;
                    }
                case 9:
                case 10:
                case 11:
                case 12:
                case 13:
                    {
                        color = ColorEnum.BrightGreen;
                        text = $"Superb  {scoreString}";
                        break;
                    }
                case 14:
                case 15:
                case 16:
                case 17:
                    {
                        color = ColorEnum.Blue;
                        text = $"Amazing {scoreString}";
                        break;
                    }
                default:
                    {
                        color = ColorEnum.Purple;
                        text = $"Stellar {scoreString}";
                        break;
                    }
            }
        }
        Game.Screen.Print(color, text, screenRow, screenCol);
    }

    /// <summary>
    /// Print a number with a title, justified to nine characters
    /// </summary>
    /// <param name="title"> The title to put with the number </param>
    /// <param name="number"> The number </param>
    /// <param name="row"> The row on which to print </param>
    /// <param name="col"> The column in which to start printing </param>
    /// <param name="color"> The color in which to print the number </param>
    private void PrintLongScore(string title, int number, int row, int col, ColorEnum color)
    {
        int len = title.Length;
        Game.Screen.Print(ColorEnum.Blue, title, row, col);
        string outVal = number.ToString().PadLeft(9);
        Game.Screen.Print(color, outVal, row, col + len);
    }

    /// <summary>
    /// Print a number with a title, justified to six characters
    /// </summary>
    /// <param name="title"> The title to put with the number </param>
    /// <param name="number"> The number </param>
    /// <param name="row"> The row on which to print </param>
    /// <param name="col"> The column in which to start printing </param>
    /// <param name="color"> The color in which to print the number </param>
    private void PrintShortScore(string header, int num, int row, int col, ColorEnum color)
    {
        int len = header.Length;
        Game.Screen.Print(ColorEnum.Blue, header, row, col);
        Game.Screen.Print(ColorEnum.Blue, "   ", row, col + len);
        string outVal = num.ToString().PadLeft(6);
        Game.Screen.Print(color, outVal, row, col + len + 3);
    }
}
