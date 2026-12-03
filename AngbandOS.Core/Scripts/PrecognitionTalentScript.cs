// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class PrecognitionTalentScript : UniversalScript
{
    private PrecognitionTalentScript(Game game) : base(game) { }
    public override void ExecuteScript()
    {
        if (Game.ExperienceLevel.Value > 44)
        {
            Game.RunScript(nameof(LightScript));
        }
        else if (Game.ExperienceLevel.Value > 19)
        {
            Game.RunScript(nameof(MapAreaScript));
        }
        bool isIdentified;
        if (Game.ExperienceLevel.Value < 30)
        {
            isIdentified = Game.RunIdentifiedScript(nameof(DetectNormalMonstersScript));
            if (Game.ExperienceLevel.Value > 14)
            {
                isIdentified |= Game.DetectInvisibleMonsters();
            }
            if (Game.ExperienceLevel.Value > 4)
            {
                isIdentified |= Game.DetectTraps();
            }
        }
        else
        {
            isIdentified = Game.RunIdentifiedScript(nameof(DetectionScript));
        }
        if (Game.ExperienceLevel.Value > 24 && Game.ExperienceLevel.Value < 40)
        {
            Game.RunScript(nameof(Telepathy1xTimerScript));
        }
        if (!isIdentified)
        {
            Game.MsgPrint("You feel safe.");
        }
    }
}
