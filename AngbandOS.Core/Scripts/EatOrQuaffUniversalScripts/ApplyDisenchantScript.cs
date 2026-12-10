// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class ApplyDisenchantScript : EatOrQuaffUniversalScript, IGetKey
{
    private ApplyDisenchantScript(Game game) : base(game) {  }

    public virtual string Key => GetType().Name;
    public string GetKey => Key;
    public void Bind() { }
    public void RestoreGame(RestoreGameState restoreGameState) { }
    public void InitializationComplete() { }

    /// <summary>
    /// Executes the script and returns a success result.
    /// </summary>
    /// <returns></returns>
    public override IdentifiedResultEnum ExecuteEatOrQuaffScript()
    {
        // Select an inventory slot where items can be disenchanted.  All armor (Body, head, cloak, arms, hands and feet), melee and ranged wield slots are eligible.
        InventoryContainer? inventorySlot = Game.SingletonRepository.ToWeightedRandom<InventoryContainer>(_inventorySlot => _inventorySlot.IsArmor || _inventorySlot.IsMeleeWeapon || _inventorySlot.IsRangedWeapon).ChooseOrDefault();
        if (inventorySlot == null)
        {
            // There are no inventory slots capable of being disenchanted.
            return IdentifiedResultEnum.False;
        }

        // Select an item in the inventory slot to be disenchanted.
        int i = inventorySlot.WeightedRandom.ChooseOrDefault();
        Item? oPtr = Game.GetInventoryItem(i);

        // The chosen slot does not have an item to disenchant.
        if (oPtr == null)
        {
            return IdentifiedResultEnum.False;
        }
        if (oPtr.EffectiveAttributeSet.MeleeToHit <= 0 && oPtr.EffectiveAttributeSet.ToDamage <= 0 && oPtr.EffectiveAttributeSet.BonusArmorClass <= 0)
        {
            return IdentifiedResultEnum.False;
        }
        string oName = oPtr.GetDescription(false);
        string s;
        if (oPtr.IsArtifact && Game.RandomLessThan(100) < 71)
        {
            s = oPtr.StackCount != 1 ? "" : "s";
            Game.MsgPrint($"Your {oName} ({inventorySlot.Label(oPtr)}) resist{s} disenchantment!");
            return IdentifiedResultEnum.True;
        }
        if (oPtr.EffectiveAttributeSet.MeleeToHit > 0)
        {
            oPtr.EffectiveAttributeSet.MeleeToHit--;
        }
        if (oPtr.EffectiveAttributeSet.MeleeToHit > 5 && Game.RandomLessThan(100) < 20)
        {
            oPtr.EffectiveAttributeSet.MeleeToHit--;
        }
        if (oPtr.EffectiveAttributeSet.ToDamage > 0)
        {
            oPtr.EffectiveAttributeSet.ToDamage--;
        }
        if (oPtr.EffectiveAttributeSet.ToDamage > 5 && Game.RandomLessThan(100) < 20)
        {
            oPtr.EffectiveAttributeSet.ToDamage--;
        }
        if (oPtr.EffectiveAttributeSet.BonusArmorClass > 0)
        {
            oPtr.EffectiveAttributeSet.BonusArmorClass--;
        }
        if (oPtr.EffectiveAttributeSet.BonusArmorClass > 5 && Game.RandomLessThan(100) < 20)
        {
            oPtr.EffectiveAttributeSet.BonusArmorClass--;
        }
        s = oPtr.StackCount != 1 ? "were" : "was";
        Game.MsgPrint($"Your {oName} ({inventorySlot.Label(oPtr)}) {s} disenchanted!");
        Game.SingletonRepository.Get<FlaggedAction>(nameof(UpdateBonusesFlaggedAction)).Set();
        return IdentifiedResultEnum.True;
    }
}
