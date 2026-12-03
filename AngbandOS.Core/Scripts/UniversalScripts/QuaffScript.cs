// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class QuaffScript : UniversalScript
{
    private QuaffScript(Game game) : base(game) { }

    /// <summary>
    /// Executes the quaff script.
    /// </summary>
    /// <returns></returns>
    public override void ExecuteScript()
    {
        if (!Game.SelectItem(out Item? item, "Quaff which potion? ", false, true, true, Game.SingletonRepository.Get<ItemFilter>(nameof(CanBeQuaffedItemFilter))))
        {
            Game.MsgPrint("You have no potions to quaff.");
            return;
        }
        if (item == null)
        {
            return;
        }

        // Make sure the item is a potion
        if (item.QuaffTuple == null)
        {
            Game.MsgPrint("That is not a potion!");
            return;
        }
        Game.PlaySound(SoundEffectEnum.Quaff);

        // Drinking a potion costs a whole turn
        Game.EnergyUse = 100;
        int itemLevel = item.LevelNormallyFound;

        // Do the actual potion effect
        IdentifiedResultEnum identifiedResult = item.QuaffTuple.Value.QuaffScript.ExecuteEatOrQuaffScript();

        // Skeletons are messy drinkers
        if (Game.Race.SmashAfterConsumptionChanceAndMessage is not null)
        {
            if (Game.DieRoll(Game.Race.SmashAfterConsumptionChanceAndMessage.Value.Chance1In) == 1)
            {
                Game.MsgPrint(Game.Race.SmashAfterConsumptionChanceAndMessage.Value.SmashMessage);
                item.Smash(null, Game.MapY.Value, Game.MapX.Value);
            }
        }

        Game.SingletonRepository.Get<FlaggedAction>(nameof(NoticeCombineAndReorderGroupSetFlaggedAction)).Set();

        // We may now know the potion's type
        item.ObjectTried();
        if (identifiedResult == IdentifiedResultEnum.True && !item.IsFlavorAware)
        {
            item.IsFlavorAware = true;
            Game.GainExperience((itemLevel + (Game.ExperienceLevel.Value >> 1)) / Game.ExperienceLevel.Value);
        }

        // Most potions give us a bit of food too
        Game.SetFood(Game.Food.Value + item.NutritionalValue);

        bool channeled = false;
        // If we're a channeler, we might be able to spend mana instead of using it up
        if (Game.CharacterClass.CanUseManaInsteadOfConsumingItem)
        {
            channeled = Game.DoCmdChannel(item, item.QuaffTuple.Value.ManaEquivalent);
        }
        if (!channeled)
        {
            // We didn't channel it, so use up one potion from the stack
            item.ModifyStackCount(-1);
            item.ItemDescribe();
            item.ItemOptimize();
        }
    }
}
