
// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Functions;

internal class IsCarryingItemThatProvidesSunlightBoolFunction : BoolFunction
{
    private IsCarryingItemThatProvidesSunlightBoolFunction(Game game) : base(game) { } // This object is a singleton.
    public override bool GetBoolValue
    {
        get
        {
            foreach (InventoryContainer inventorySlot in Game.SingletonRepository.Get<InventoryContainer>())
            {
                foreach (int index in inventorySlot.InventorySlots)
                {
                    Item? oPtr = Game.GetInventoryItem(index);
                    if (oPtr != null && oPtr.ProvidesSunlight)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
    protected override string[]? DependencyNames => new string[]
    {
        nameof(SpareSpellSlotsIntField)
    };
}
