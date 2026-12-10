// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”

using System;
namespace AngbandOS.Core;

internal class MeleeWeaponEquipmentInventoryContainer : EquipmentInventoryContainer
{
    private MeleeWeaponEquipmentInventoryContainer(Game game) : base(game) { } // This object is a singleton
    public override int[] InventorySlots => new int[] { InventorySlotEnum.MeleeWeapon };
    public override int SortOrder => 1;
    public override string Label(Item oPtr) => "a";
    public override bool IsMeleeWeapon => true;
    public override string WieldPhrase => "You are wielding";
    public override string TakeOffMessage(Item oPtr) => "You were wielding";

    /// <summary>
    /// Returns true, because the melee weapon slot is the only slot that get 100% sense chance.
    /// </summary>
    public override bool IdentitySenseChanceTest => true;
    public override void AddItem(Item item)
    {
        Game.SetInventoryItem(InventorySlotEnum.MeleeWeapon, item);
        Game.WeightCarried += item.EffectiveAttributeSet.GetSummationValue(nameof(WeightAttribute));
    }
    public override string MentionUse(int? index)
    {
        string p = "Wielding";
        if (Count > 0 && index.HasValue)
        {
            Item? oPtr = Game.GetInventoryItem(index.Value);
            if (oPtr != null && Game.SingletonRepository.Get<Ability>(nameof(StrengthAbility)).StrMaxWeaponWeight < oPtr.EffectiveAttributeSet.GetSummationValue(nameof(WeightAttribute)) / 10)
            {
                p = "Just lifting";
            }
        }
        return p;
    }

    public override string DescribeItemLocation(Item oPtr)
    {
        string p = "attacking monsters with";

        // Check to see if we have a weapon.
        if (oPtr != null && Game.SingletonRepository.Get<Ability>(nameof(StrengthAbility)).StrMaxWeaponWeight < oPtr.EffectiveAttributeSet.GetSummationValue(nameof(WeightAttribute)) / 10)
        {
            p = "just lifting";
        }
        return p;
    }
}