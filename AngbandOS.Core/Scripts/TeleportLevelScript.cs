// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class TeleportLevelScript : Script, IScript, ICastSpellScript, IReadScrollOrUseStaffScript
{
    private TeleportLevelScript(Game game) : base(game) { }

    public void ExecuteCastSpellScript(Spell spell)
    {
        ExecuteScript();
    }

    /// <summary>
    /// Executes the script and returns false.
    /// </summary>
    /// <returns></returns>
    public IdentifiedAndUsedResult ExecuteReadScrollOrUseStaffScript()
    {
        ExecuteScript();
        return new IdentifiedAndUsedResult(true, true);
    }

    /// <summary>
    /// Executes the script.
    /// </summary>
    /// <returns></returns>
    public void ExecuteScript()
    {
        if (Game.HasAntiTeleport)
        {
            Game.MsgPrint("A mysterious force prevents you from teleporting!");
            return;
        }
        var downDesc = Game.CurDungeon.Tower ? "You rise up through the ceiling." : "You sink through the floor.";
        var upDesc = Game.CurDungeon.Tower ? "You sink through the floor." : "You rise up through the ceiling.";
        if (Game.CurrentDepth.GetIntValue <= 0)
        {
            Game.MsgPrint(downDesc);
            Game.MsgPrint(string.Empty);
            Game.HandleStuff();
            Game.UpdateScreen();
            Game.CurrentDepth.AddValue(1);
            Game.NewLevelFlag = true;
        }
        else if (Game.IsQuest(Game.CurrentDepth.GetIntValue) || Game.CurrentDepth.GetIntValue >= Game.CurDungeon.MaxLevel)
        {
            Game.MsgPrint(upDesc);
            Game.MsgPrint(string.Empty);
            Game.HandleStuff();
            Game.UpdateScreen();
            Game.CurrentDepth.AddValue(-1);
            Game.NewLevelFlag = true;
        }
        else if (Game.RandomLessThan(100) < 50)
        {
            Game.MsgPrint(upDesc);
            Game.MsgPrint(string.Empty);
            Game.HandleStuff();
            Game.UpdateScreen();
            Game.CurrentDepth.AddValue(-1);
            Game.NewLevelFlag = true;
            Game.CameFrom = LevelStartEnum.StartRandom;
        }
        else
        {
            Game.MsgPrint(downDesc);
            Game.MsgPrint(string.Empty);
            Game.HandleStuff();
            Game.UpdateScreen();
            Game.CurrentDepth.AddValue(1);
            Game.NewLevelFlag = true;
        }
        Game.MsgPrint(string.Empty);
        Game.HandleStuff();
        Game.UpdateScreen();
        Game.CurrentDepth.AddValue(1);
        Game.NewLevelFlag = true;
        Game.PlaySound(SoundEffectEnum.TeleportLevel);
    }
    public string LearnedDetails => "";
}
