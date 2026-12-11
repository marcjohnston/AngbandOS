// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.BirthStages;

internal class CharacterClassSelectionBirthStage : BirthStage
{
    private int currentSelection = 14;

    public override DictionaryGameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(base.SaveGame(saveGameState),
            (nameof(currentSelection), saveGameState.CreateGameStateBag(currentSelection))
        );
    }
    private CharacterClassSelectionBirthStage(Game game) : base(game) { }

    public override BirthStage? Render()
    {
        DisplayPartialCharacter();
        string[]? menuItems = Game.SingletonRepository.Get<CharacterClass>()
            .OrderBy(_characterClass => _characterClass.Title)
            .Select(_characterClass => _characterClass.Title)
            .ToArray(); ;
        Game.Screen.Print(ColorEnum.Orange, "[Use up and down to select an option, right to confirm, or left to go back.]", 43, 1);
        while (!Game.Shutdown)
        {
            Game.MenuDisplay(currentSelection, menuItems);
            RenderSelection(currentSelection);
            char c = Game.GetAndRecordKeystroke();
            switch (c)
            {
                case '8':
                    if (currentSelection > 0)
                    {
                        currentSelection--;
                    }
                    break;
                case '2':
                    if (currentSelection < menuItems.Length - 1)
                    {
                        currentSelection++;
                    }
                    break;
                case '6':
                    return GoForward(currentSelection);
                case '4':
                    return GoBack();
                case 'h':
                    Game.ShowManual();
                    break;
            }
        }
        return null;
    }

    public override void Bind()
    {
        base.Bind();
    }

    public override void RestoreGame(RestoreGameState restoreGameState)
    {
        base.RestoreGame(restoreGameState);
        currentSelection = restoreGameState.GetByKey(nameof(currentSelection)).GetInt();
    }

    /// <summary>
    /// Renders the details of a Character Class during the Birth selection process.
    /// </summary>
    /// <param name="characterClass"></param>

    private bool RenderSelection(int index)
    {
        CharacterClass[] classes = Game.SingletonRepository.Get<CharacterClass>()
            .OrderBy(_characterClass => _characterClass.Title)
            .ToArray();
        //Array.ForEach(classes, _characterClass => _characterClass.RefreshAndSquashAttributeSet());

        CharacterClass characterClass = classes[index];
        ReadOnlyAttributeSet characterClassAttributeSet = characterClass.GetEffectiveAttributeSet();
        Game.Screen.Print(ColorEnum.Purple, "STR:", 36, 21);
        Game.Screen.Print(ColorEnum.Purple, "INT:", 37, 21);
        Game.Screen.Print(ColorEnum.Purple, "WIS:", 38, 21);
        Game.Screen.Print(ColorEnum.Purple, "DEX:", 39, 21);
        Game.Screen.Print(ColorEnum.Purple, "CON:", 40, 21);
        Game.Screen.Print(ColorEnum.Purple, "CHA:", 41, 21);
        Game.DisplayStatBonus(26, 36, characterClassAttributeSet.GetInt(nameof(BonusStrengthAttribute)));
        Game.DisplayStatBonus(26, 37, characterClassAttributeSet.GetInt(nameof(BonusIntelligenceAttribute)));
        Game.DisplayStatBonus(26, 38, characterClassAttributeSet.GetInt(nameof(BonusWisdomAttribute)));
        Game.DisplayStatBonus(26, 39, characterClassAttributeSet.GetInt(nameof(BonusDexterityAttribute)));
        Game.DisplayStatBonus(26, 40, characterClassAttributeSet.GetInt(nameof(BonusConstitutionAttribute)));
        Game.DisplayStatBonus(26, 41, characterClassAttributeSet.GetInt(nameof(BonusCharismaAttribute)));
        Game.Screen.Print(ColorEnum.Purple, "Disarming   :", 36, 53);
        Game.Screen.Print(ColorEnum.Purple, "Magic Device:", 37, 53);
        Game.Screen.Print(ColorEnum.Purple, "Saving Throw:", 38, 53);
        Game.Screen.Print(ColorEnum.Purple, "Stealth     :", 39, 53);
        Game.Screen.Print(ColorEnum.Purple, "Fighting    :", 40, 53);
        Game.Screen.Print(ColorEnum.Purple, "Shooting    :", 41, 53);
        Game.Screen.Print(ColorEnum.Purple, "Experience  :", 36, 31);
        Game.Screen.Print(ColorEnum.Purple, "Hit Dice    :", 37, 31);
        Game.Screen.Print(ColorEnum.Purple, "Infra-Vision:", 38, 31);
        Game.Screen.Print(ColorEnum.Purple, "Searching   :", 39, 31);
        Game.Screen.Print(ColorEnum.Purple, "Perception  :", 40, 31);
        Game.DisplayAPlusB(67, 36, characterClassAttributeSet.GetInt(nameof(DisarmTrapsAttribute)), characterClass.DisarmBonusPerLevel);
        Game.DisplayAPlusB(67, 37, characterClassAttributeSet.GetInt(nameof(UseDeviceAttribute)), characterClassAttributeSet.GetInt(nameof(UseDeviceBonusPerLevelAttribute)));
        Game.DisplayAPlusB(67, 38, characterClassAttributeSet.GetInt(nameof(SavingThrowAttribute)), characterClassAttributeSet.GetInt(nameof(SavingThrowBonusPerLevelAttribute)));
        Game.DisplayAPlusB(67, 39, characterClassAttributeSet.GetInt(nameof(StealthAttribute)), characterClassAttributeSet.GetInt(nameof(StealthBonusPerLevelAttribute)));
        Game.DisplayAPlusB(67, 40, characterClass.MeleeToHit, characterClass.MeleeAttackBonusPerLevel);
        Game.DisplayAPlusB(67, 41, characterClassAttributeSet.GetInt(nameof(RangedToHitAttribute)), characterClassAttributeSet.GetInt(nameof(RangedToHitBonusPerLevelAttribute)));
        string buf = "+" + characterClass.ExperienceFactor + "%";
        Game.Screen.Print(ColorEnum.Black, buf, 36, 45);
        buf = "1d" + characterClass.HitDieBonus;
        Game.Screen.Print(ColorEnum.Black, buf, 37, 45);
        Game.Screen.Print(ColorEnum.Black, "-", 38, 45);
        buf = $"{characterClassAttributeSet.GetInt(nameof(SearchAttribute)):0}%";
        Game.Screen.Print(ColorEnum.Black, buf, 39, 45);
        buf = $"{characterClassAttributeSet.GetInt(nameof(PerceptionAttribute)):0}%";
        Game.Screen.Print(ColorEnum.Black, buf, 40, 45);

        int y = 30;
        foreach (string classInfo in characterClass.Info)
        {
            Game.Screen.Print(ColorEnum.Purple, classInfo, y, 20);
            y++;
        }
        return true;
    }
    private BirthStage? GoForward(int index)
    {
        CharacterClass[] classes = Game.SingletonRepository.Get<CharacterClass>()
            .OrderBy(_characterClass => _characterClass.Title)
            .ToArray();

        Game.CharacterClass = classes[index];
        return Game.SingletonRepository.Get<BirthStage>(nameof(RaceSelectionBirthStage));
    }

    private BirthStage? GoBack()
    {
        return Game.SingletonRepository.Get<BirthStage>(nameof(IntroductionBirthStage));
    }
}