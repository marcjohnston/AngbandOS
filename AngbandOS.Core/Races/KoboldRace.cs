// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Races;

internal class KoboldRace : Race
{
    private KoboldRace(Game game) : base(game) { }
    protected override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(KoboldRaceItemEnhancement)) 
    };
    public override string Title => "Kobold";
    public override int BasePerception => 8;
    public override int MeleeToHit => 10;
    public override int RangedToHit => -8;
    public override int HitDieBonus => 9;
    public override int ExperienceFactor => 125;
    public override int BaseAge => 11;
    public override int AgeRange => 3;
    public override int InfraVision => 3;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(WarriorCharacterClass), nameof(RogueCharacterClass), nameof(ChosenOneCharacterClass), nameof(MysticCharacterClass) };
    public override string Description => "Kobolds are small reptillian creatures whose claims to be\nrelated to dragons are generally not taken seriously. They\nare resistant to poison, and can learn to throw poison\ndarts (at lvl 9).";

    /// <summary>
    /// Kobold 82->83->24->25->26->End
    /// </summary>
    public override int Chart => 82;

    protected override string? RacialPowerScriptBindingKey => nameof(UseRacialPowerScript);
    protected override string GenerateNameSyllableSetBindingKey => nameof(HobbitSyllableSet);
    protected override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (12, "poison dart", "8", ("dam", "X"), nameof(DexterityAbility), "You can throw a dart of poison"),
    };
}
