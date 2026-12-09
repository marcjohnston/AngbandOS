// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal abstract class BirthStage : IGetKey, ISaveGameState
{
    protected Game Game { get; }
    public string GetKey => Key;
    protected BirthStage(Game game)
    {
        Game = game;
    }

    public virtual GameStateBag? SaveGame(SaveGameState saveGameState) => null;


    public virtual string Key => GetType().Name;

    public virtual void Bind() { }

    public virtual void RestoreGame(RestoreGameState restoreGameState) { }

    public virtual void InitializationComplete() { }

    /// <summary>
    /// Renders the birth stage and returns the next birth stage to render or null when either the birth stage is complete or the Game.Shutdown is true.
    /// </summary>
    /// <returns></returns>
    public abstract BirthStage? Render();

    protected void DisplayPartialCharacter()
    {
        const string spaces = "                 ";
        Game.Screen.Clear(0);
        Game.Screen.Print(ColorEnum.Blue, "Name        :", 2, 1);
        Game.Screen.Print(ColorEnum.Brown, Game.PlayerName.Value ?? spaces, 2, 15);
        Game.Screen.Print(ColorEnum.Blue, "Gender      :", 3, 1);
        Game.Screen.Print(ColorEnum.Brown, Game.Gender?.Title ?? spaces, 3, 15);
        Game.Screen.Print(ColorEnum.Blue, "Race        :", 4, 1);
        Game.Screen.Print(ColorEnum.Brown, Game.Race?.Title ?? spaces, 4, 15);
        Game.Screen.Print(ColorEnum.Blue, "Class       :", 5, 1);
        Game.Screen.Print(ColorEnum.Brown, Game.CharacterClass?.Title ?? spaces, 5, 15);
        if (Game.CanCastSpells)
        {
            Game.Screen.Print(ColorEnum.Blue, "Magic       :", 6, 1);
            Game.Screen.Print(ColorEnum.Brown, Game.RealmNames(Game.PrimaryRealm, Game.SecondaryRealm, spaces), 6, 15);
        }
        Game.Screen.Print(ColorEnum.Blue, "Birthday", 2, 32);
        Game.Screen.Print(ColorEnum.Blue, "Age          ", 3, 32);
        Game.Screen.Print(ColorEnum.Blue, "Height       ", 4, 32);
        Game.Screen.Print(ColorEnum.Blue, "Weight       ", 5, 32);
        Game.Screen.Print(ColorEnum.Blue, "Social Class ", 6, 32);
        Game.Screen.Print(ColorEnum.Blue, "STR:", 2, 61);
        Game.Screen.Print(ColorEnum.Blue, "INT:", 3, 61);
        Game.Screen.Print(ColorEnum.Blue, "WIS:", 4, 61);
        Game.Screen.Print(ColorEnum.Blue, "DEX:", 5, 61);
        Game.Screen.Print(ColorEnum.Blue, "CON:", 6, 61);
        Game.Screen.Print(ColorEnum.Blue, "CHA:", 7, 61);
        Game.Screen.Print(ColorEnum.Blue, "STR:", 14, 1);
        Game.Screen.Print(ColorEnum.Blue, "INT:", 15, 1);
        Game.Screen.Print(ColorEnum.Blue, "WIS:", 16, 1);
        Game.Screen.Print(ColorEnum.Blue, "DEX:", 17, 1);
        Game.Screen.Print(ColorEnum.Blue, "CON:", 18, 1);
        Game.Screen.Print(ColorEnum.Blue, "CHA:", 19, 1);
        Game.Screen.Print(ColorEnum.Blue, "STR:", 22, 1);
        Game.Screen.Print(ColorEnum.Blue, "INT:", 23, 1);
        Game.Screen.Print(ColorEnum.Blue, "WIS:", 24, 1);
        Game.Screen.Print(ColorEnum.Blue, "DEX:", 25, 1);
        Game.Screen.Print(ColorEnum.Blue, "CON:", 26, 1);
        Game.Screen.Print(ColorEnum.Blue, "CHA:", 27, 1);
        Game.Screen.Print(ColorEnum.Purple, "Initial", 21, 6);
        Game.Screen.Print(ColorEnum.Brown, "Race Class Mods", 21, 14);
        Game.Screen.Print(ColorEnum.Green, "Actual", 21, 30);
        Game.Screen.Print(ColorEnum.Red, "Reduced", 21, 37);
        Game.Screen.Print(ColorEnum.Blue, "abcdefghijklm@", 21, 45);
        Game.Screen.Print(ColorEnum.Grey, "..............", 22, 45);
        Game.Screen.Print(ColorEnum.Grey, "..............", 23, 45);
        Game.Screen.Print(ColorEnum.Grey, "..............", 24, 45);
        Game.Screen.Print(ColorEnum.Grey, "..............", 25, 45);
        Game.Screen.Print(ColorEnum.Grey, "..............", 26, 45);
        Game.Screen.Print(ColorEnum.Grey, "..............", 27, 45);
        Game.Screen.Print(ColorEnum.Blue, "Modifications", 28, 45);
        if (Game.CharacterClass is not null)
        {
            ReadOnlyAttributeSet characterClassAttributeSet = Game.CharacterClass.GetEffectiveAttributeSet();
            Game.Screen.Print(ColorEnum.Brown, characterClassAttributeSet.GetInt(nameof(BonusStrengthAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 0, 20);
            Game.Screen.Print(ColorEnum.Brown, characterClassAttributeSet.GetInt(nameof(BonusIntelligenceAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 1, 20);
            Game.Screen.Print(ColorEnum.Brown, characterClassAttributeSet.GetInt(nameof(BonusWisdomAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 2, 20);
            Game.Screen.Print(ColorEnum.Brown, characterClassAttributeSet.GetInt(nameof(BonusDexterityAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 3, 20);
            Game.Screen.Print(ColorEnum.Brown, characterClassAttributeSet.GetInt(nameof(BonusConstitutionAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 4, 20);
            Game.Screen.Print(ColorEnum.Brown, characterClassAttributeSet.GetInt(nameof(BonusCharismaAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 5, 20);
        }
        if (Game.Race is not null)
        {
            ReadOnlyAttributeSet raceAttributeSet = Game.Race.GetEffectiveAttributeSet();
            Game.Screen.Print(ColorEnum.Brown, raceAttributeSet.GetInt(nameof(BonusStrengthAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 0, 14);
            Game.Screen.Print(ColorEnum.Brown, raceAttributeSet.GetInt(nameof(BonusIntelligenceAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 1, 14);
            Game.Screen.Print(ColorEnum.Brown, raceAttributeSet.GetInt(nameof(BonusWisdomAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 2, 14);
            Game.Screen.Print(ColorEnum.Brown, raceAttributeSet.GetInt(nameof(BonusDexterityAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 3, 14);
            Game.Screen.Print(ColorEnum.Brown, raceAttributeSet.GetInt(nameof(BonusConstitutionAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 4, 14);
            Game.Screen.Print(ColorEnum.Brown, raceAttributeSet.GetInt(nameof(BonusCharismaAttribute)).ToString("+0;-0;+0").PadLeft(3), 22 + 5, 14);
         }
    }
}
