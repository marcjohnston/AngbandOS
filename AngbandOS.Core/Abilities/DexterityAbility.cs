// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal class DexterityAbility : Ability
{
    private DexterityAbility(Game game) : base(game) { } // This object is a singleton

    /// <inheritdoc/>
    public override string IncreaseAdjustmentTableBindingKey => nameof(BasicAbilityIncreaseAdjustmentTable);

    /// <inheritdoc/>
    public override string DecreaseAdjustmentTableBindingKey => nameof(BasicAbilityDecreaseAdjustmentTable);

    public override bool HasSustain => Game.HasSustainDexterity;
    public override string DescStatNeg => "clumsy";
    public override string DescStatPos => "dextrous";
    public override string Act => "agile";
    public override string Abbreviation => "DEX";
}
