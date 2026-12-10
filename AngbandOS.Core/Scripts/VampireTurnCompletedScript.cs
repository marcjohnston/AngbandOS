// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class VampireTurnCompletedScript : UniversalScript
{
    private VampireTurnCompletedScript(Game game) : base(game) { }
    public override void ExecuteScript()
    {
        IBoolValue isAboveGround = Game.SingletonRepository.Get<IBoolValue>(nameof(IsAboveGroundBoolFunction));
        IBoolValue isDaytime = Game.SingletonRepository.Get<IBoolValue>(nameof(IsDaytimeBoolFunction));
        IBoolValue currentGridTileIsSelfLitBoolFunction = Game.SingletonRepository.Get<IBoolValue>(nameof(CurrentGridTileIsSelfLitBoolFunction));

        IBoolValue hasLightResistanceBoolField = Game.SingletonRepository.Get<IBoolValue>(nameof(HasLightResistanceBoolField));
        IBoolValue invulnerabilityTimer = Game.SingletonRepository.Get<IBoolValue>(nameof(InvulnerabilityTimer));

        if (!hasLightResistanceBoolField.GetBoolValue && !invulnerabilityTimer.GetBoolValue)
        {
            if (isAboveGround.GetBoolValue && isDaytime.GetBoolValue && currentGridTileIsSelfLitBoolFunction.GetBoolValue)
            {
                Game.MsgPrint("The sun's rays scorch your undead flesh!");
                Game.TakeHit(1, "sunlight");
            }

            // Are we also carrying an item that provides sunlight? If so, we take a hit as well.
            foreach (InventoryContainer inventorySlot in Game.SingletonRepository.Get<InventoryContainer>())
            {
                foreach (int index in inventorySlot.InventorySlots)
                {
                    Item? oPtr = Game.GetInventoryItem(index);
                    if (oPtr != null && oPtr.ProvidesSunlight)
                    {
                        string oName = oPtr.GetDescription(false);
                        Game.MsgPrint($"The {oName} scorches your undead flesh!");
                        oName = oPtr.GetDescription(true);
                        string ouch = $"wielding {oName}";
                        if (Game.InvulnerabilityTimer.Value == 0)
                        {
                            Game.TakeHit(1, ouch);
                            return;
                        }
                    }
                }
            }
        }
    }
}