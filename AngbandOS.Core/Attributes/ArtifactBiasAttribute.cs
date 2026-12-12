// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal class ArtifactBiasAttribute : Attribute
{
    private ArtifactBiasAttribute(Game game) : base(game, true) { }
    public override string Key => GetType().Name;
    public override EffectiveAttributeValue CreateEffectiveAttributeValue() => new ArtifactBiasEffectiveAttributeValue(Game, this);
    public override string ToString()
    {
        return $"Bias: {base.ToString()}";
    }
}
