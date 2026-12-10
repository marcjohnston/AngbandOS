// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.WieldSlots;

internal class HandsWieldSlot : EquipmentWieldSlot
{
    private HandsWieldSlot(Game game) : base(game) { } // This object is a singleton
    private bool RestrictingGloves;
    public override string Label(Item oPtr) => "l";
    public override int[] InventorySlots => new int[] { InventorySlotEnum.Hands };
    public override string MentionUse(int? index) => "On hands";
    public override string DescribeItemLocation(Item oPtr) => "wearing on your hands";
    public override int BareArmorClassBonus => Game.ExperienceLevel.Value > 4 ? Game.ExperienceLevel.Value / 2 : 0;
    public override bool IsWeightRestricting => true;
    public override bool IsArmor => true;
    public override int SortOrder => 12;

    public override DictionaryGameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(base.SaveGame(saveGameState),
            (nameof(RestrictingGloves), saveGameState.CreateGameStateBag(RestrictingGloves))
        );
    }

    public override void AddItem(Item item)
    {
        Game.SetInventoryItem(InventorySlotEnum.Hands, item);
        Game.WeightCarried += item.EffectiveAttributeSet.GetSummationValue(nameof(WeightAttribute));
    }
    public override int CalcMana(Game game, int msp)
    {
        if (Game.CharacterClass.CoveredHandsRestrictCasting)
        {
            bool previousRestrictingGloves = RestrictingGloves;
            RestrictingGloves = false;
            foreach (int index in InventorySlots)
            {
                Item? oPtr = Game.GetInventoryItem(index);
                if (oPtr != null && !oPtr.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(FreeActAttribute)).Get() && oPtr.EffectiveAttributeSet.Dexterity == 0)
                {
                    msp = 3 * msp / 4;
                    RestrictingGloves = true;
                }
            }
            if (RestrictingGloves && !previousRestrictingGloves)
            {
                Game.MsgPrint("Your covered hands feel unsuitable for spellcasting.");
            }
            else if (!RestrictingGloves && previousRestrictingGloves)
            {
                Game.MsgPrint("Your hands feel more suitable for spellcasting.");
            }
        }
        return msp;
    }
}