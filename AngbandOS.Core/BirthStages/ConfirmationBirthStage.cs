// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.BirthStages;

internal class ConfirmationBirthStage : BirthStage
{
    private ConfirmationBirthStage(Game game) : base(game) { }

    private void AdjustAbility(Ability ability, int bonus)
    {
        ability.Adjusted = Game.AbilityScores.ApplyBonus(ability.InnateMax, bonus);
    }
    private void GetStats()
    {
        InnateTotals innateTotals = Game.GetInnateTotals(Game.CharacterClass, Game.Race);

        int primeMinimum = Math.Min(14 * AbilityScoreRules.Step, Game.AbilityScores.MaximumInnate);
        if (!innateTotals.MaxInnates.Any(value => Game.AbilityScores.ClampInnate(AbilityScoreRules.FromClassic(value)) >= primeMinimum))
            throw new InvalidOperationException("The birth scores cannot satisfy the prime ability minimum.");

        while (true)
        {
            // Assign the innate max stats to each of the abilities. The max stats are randomly assigned to each ability, but the total of the max stats is always the same.
            List<int> maxList = new List<int>(innateTotals.MaxInnates);
            foreach (Ability ability in Game.SingletonRepository.Get<Ability>()) // There are six abilities
            {
                int maxIndex = Game.RandomLessThan(maxList.Count); // Choose a random max from the maxList
                int max = maxList[maxIndex];
                maxList.RemoveAt(maxIndex);
                ability.InnateMax = Game.AbilityScores.ClampInnate(AbilityScoreRules.FromClassic(max));

                // Assign the current innate value to the max value.
                ability.Innate = ability.InnateMax;
            }

            // Adjust each ability with the race and character class bonuses. The bonuses are applied to the innate max value to get the adjusted value.
            ReadOnlyAttributeSet characterClassAttributeSet = Game.CharacterClass.GetEffectiveAttributeSet();
            ReadOnlyAttributeSet raceAttributeSet = Game.Race.GetEffectiveAttributeSet();
            AdjustAbility(Game.SingletonRepository.Get<Ability>(nameof(CharismaAbility)), raceAttributeSet.GetInt(nameof(BonusCharismaAttribute)) + characterClassAttributeSet.GetInt(nameof(BonusCharismaAttribute)) + raceAttributeSet.GetInt(nameof(BonusCharismaAttribute)));
            AdjustAbility(Game.SingletonRepository.Get<Ability>(nameof(ConstitutionAbility)), raceAttributeSet.GetInt(nameof(BonusConstitutionAttribute)) + characterClassAttributeSet.GetInt(nameof(BonusConstitutionAttribute)) + raceAttributeSet.GetInt(nameof(BonusCharismaAttribute)));
            AdjustAbility(Game.SingletonRepository.Get<Ability>(nameof(DexterityAbility)), raceAttributeSet.GetInt(nameof(BonusDexterityAttribute)) + characterClassAttributeSet.GetInt(nameof(BonusDexterityAttribute)) + raceAttributeSet.GetInt(nameof(BonusCharismaAttribute)));
            AdjustAbility(Game.SingletonRepository.Get<Ability>(nameof(IntelligenceAbility)), raceAttributeSet.GetInt(nameof(BonusIntelligenceAttribute)) + characterClassAttributeSet.GetInt(nameof(BonusIntelligenceAttribute)) + raceAttributeSet.GetInt(nameof(BonusIntelligenceAttribute)));
            AdjustAbility(Game.SingletonRepository.Get<Ability>(nameof(StrengthAbility)), raceAttributeSet.GetInt(nameof(BonusStrengthAttribute)) + characterClassAttributeSet.GetInt(nameof(BonusStrengthAttribute)) + raceAttributeSet.GetInt(nameof(BonusStrengthAttribute)));
            AdjustAbility(Game.SingletonRepository.Get<Ability>(nameof(WisdomAbility)), raceAttributeSet.GetInt(nameof(BonusWisdomAttribute)) + characterClassAttributeSet.GetInt(nameof(BonusWisdomAttribute)) + raceAttributeSet.GetInt(nameof(BonusWisdomAttribute)));

            // The prime stat must be least 14, otherwise we need to reroll the stats. This is a requirement for the game to be playable.
            if (Game.CharacterClass.PrimeStatAbility.InnateMax >= primeMinimum)
            {
                break;
            }
        }
    }

    public override BirthStage? Render()
    {
        GetStats();
        Game.GetExtra();
        Game.GetAhw();
        Game.GetHistory();
        Game.GetStartingGold();
        Game.RefreshGods();

        if (Game.PrimaryRealm != null)
        {
            Game.PrimaryRealm.InitializeSpells();
            Game.LevelOfFirstSpell = Game.PrimaryRealm.FirstSpellLevel;

            if (Game.SecondaryRealm != null)
            {
                Game.SecondaryRealm.InitializeSpells();
                if (Game.LevelOfFirstSpell == null)
                {
                    Game.LevelOfFirstSpell = Game.SecondaryRealm.FirstSpellLevel;
                }
                else if (Game.SecondaryRealm.FirstSpellLevel != null)
                {
                    Game.LevelOfFirstSpell = Math.Min(Game.LevelOfFirstSpell.Value, Game.SecondaryRealm.FirstSpellLevel.Value);
                }
            }
        }

        Game.SpellOrder.Clear();

        Game.GooPatron = Game.SingletonRepository.ToWeightedRandom<Patron>().ChooseOrDefault();
        Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateHealthFlaggedAction)).Set();
        Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateBonusesFlaggedAction)).Set();
        Game.UpdateStuff();
        Game.Health.SetValue(Game.MaxHealth.Value);
        Game.Mana.SetValue(Game.MaxMana.Value);
        Game.Energy = 150;
        while (!Game.Shutdown)
        {
            Game.Screen.Print(ColorEnum.Orange, "[Use return to confirm, or left to go back.]", 43, 1);
            IScript showCharacterSheet = Game.SingletonRepository.Get<IScript>(nameof(RenderCharacterScript)); // TODO: This framework object uses a gamepack script
            showCharacterSheet.ExecuteScript();
            char c = Game.GetAndRecordKeystroke();
            switch (c)
            {
                case (char)13:
                    return Game.SingletonRepository.Get<BirthStage>(nameof(NamingBirthStage));
                case '4':
                    return Game.SingletonRepository.Get<BirthStage>(nameof(GenderSelectionBirthStage));
                case 'h':
                    Game.ShowManual();
                    break;
            }
        }
        return null;
    }
}
