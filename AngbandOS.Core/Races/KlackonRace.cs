// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Races;

internal class KlackonRace : Race
{
    private KlackonRace(Game game) : base(game) { }
    protected override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(KlackonRaceItemEnhancement)) 
    };
    public override string Title => "Klackon";
    public override int BasePerception => 10;
    public override int MeleeToHit => 5;
    public override int RangedToHit => 5;
    public override int HitDieBonus => 12;
    public override int ExperienceFactor => 135;
    public override int BaseAge => 20;
    public override int AgeRange => 3;
    public override int InfraVision => 2;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(WarriorCharacterClass), nameof(RangerCharacterClass), nameof(ChosenOneCharacterClass), nameof(MysticCharacterClass) };
    public override string Description => "Klackons are humanoid insects. Although most stay safe in\ntheir hive cities, a small number venture forth in search\nof adventure. The chitin of a klackon resists acid, and\ntheir ordered minds cannot be confused. They can learn to\nspit acid (at lvl 9) and they get progressively faster if\nunencumbered by armor.";

    /// <summary>
    /// Klackon 84->85->86->End
    /// </summary>
    public override int Chart => 84;

    protected override string? RacialPowerScriptBindingKey => nameof(UseRacialPowerScript);
    protected override string GenerateNameSyllableSetBindingKey => nameof(KlackonSyllableSet);
    protected override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (9, "spit acid", "9", ("dam", "X"), nameof(DexterityAbility), "You can spit acid"),
    };
}
