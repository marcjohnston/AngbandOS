// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class GoDownStairsScript : UniversalScript
{
    private GoDownStairsScript(Game game) : base(game) { }

    /// <summary>
    /// Executes the go down stairs script.
    /// </summary>
    /// <returns></returns>
    public override void ExecuteScript()
    {
        bool isTrapDoor = false;
        GridTile tile = Game.Grid[Game.MapY.Value][Game.MapX.Value];
        if (tile.FeatureType.IsTrapDoor)
        {
            isTrapDoor = true;
        }
        // Need to be on a staircase or trapdoor
        if (!tile.FeatureType.IsDownStaircase && !isTrapDoor)
        {
            Game.MsgPrint("I see no down staircase here.");
            Game.EnergyUse = 0;
            return;
        }
        // Going onto a new level takes no energy, so the monsters on that level don't get to
        // move before us
        Game.EnergyUse = 0;
        if (isTrapDoor)
        {
            Game.MsgPrint("You deliberately jump through the trap door.");
        }
        else
        {
            // If we're on the surface, enter the relevant dungeon
            if (Game.CurrentDepth.GetIntValue == 0)
            {
                Game.CurDungeon = Game.Wilderness[Game.WildernessY][Game.WildernessX].Dungeon;
                Game.MsgPrint($"You enter {Game.CurDungeon.Name}");
            }
            else
            {
                Game.MsgPrint("You enter a maze of down staircases.");
            }
            Game.MsgPrint(string.Empty);
            Game.HandleStuff();
            Game.UpdateScreen();
        }
        // If we're in a tower, a down staircase reduces our level number
        if (Game.CurDungeon.Tower)
        {
            int stairLength = Game.DieRoll(5);
            if (stairLength > Game.CurrentDepth.GetIntValue)
            {
                stairLength = 1;
            }
            Game.CurrentDepth.AddValue(-stairLength);
            if (Game.CurrentDepth.GetIntValue < 0)
            {
                Game.CurrentDepth.SetValue(0);
            }
            // If we left the dungeon, remember where we are
            if (Game.CurrentDepth.GetIntValue == 0)
            {
                Game.WildernessX = Game.CurDungeon.X;
                Game.WildernessY = Game.CurDungeon.Y;
                Game.CameFrom = LevelStartEnum.StartStairs;
            }
        }
        else
        {
            // We're not in a tower, so a down staircase increases our level number
            int stairLength = Game.DieRoll(5);
            if (stairLength > Game.CurrentDepth.GetIntValue)
            {
                stairLength = 1;
            }
            // Check if we're about to go past a quest level
            for (int i = 0; i < stairLength; i++)
            {
                Game.CurrentDepth.AddValue(1);
                if (Game.IsQuest(Game.CurrentDepth.GetIntValue))
                {
                    // Stop on the quest level
                    break;
                }
            }
            // Don't go past the max dungeon level
            if (Game.CurrentDepth.GetIntValue > Game.CurDungeon.MaxLevel)
            {
                Game.CurrentDepth.SetValue(Game.CurDungeon.MaxLevel);
            }
            // From the surface we always go to the first level
            if (Game.CurrentDepth.GetIntValue == 0)
            {
                Game.CurrentDepth.AddValue(1);
            }
        }
        // We need a new level
        Game.NewLevelFlag = true;
        if (!isTrapDoor)
        {
            // Create an up staircase if we went down a staircase
            Game.CreateUpStair = true;
        }
    }
}
