// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.GetItemProperties;

internal class IsTooHeavyToWieldBooleanGetItemProperty : GetItemProperty<bool>
{
    public IsTooHeavyToWieldBooleanGetItemProperty(Game game) : base(game) { }

    public override string DebugDescription => "IsTooHeavyToWield";
    public override bool Get(Item item)
    {
        Ability strengthAbility = Game.SingletonRepository.Get<Ability>(nameof(StrengthAbility));
        return strengthAbility.StrMaxWeaponWeight < item.EffectiveAttributeSet.GetSummationValue(nameof(WeightAttribute)) / 10;
    }
}

