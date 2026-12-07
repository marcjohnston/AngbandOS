// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Races;

internal class GolemRace : Race
{
    private GolemRace(Game game) : base(game) { }
    protected override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(GolemRaceItemEnhancement)),
        (35, nameof(GolemRaceLevel35ItemEnhancement))
    };
    public override string Title => "Golem";
    public override int BasePerception => 8;
    public override int MeleeToHit => 20;
    public override int RangedToHit => 0;
    public override int HitDieBonus => 12;
    public override int ExperienceFactor => 200;
    public override int BaseAge => 1;
    public override int AgeRange => 100;
    public override int InfraVision => 4;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(WarriorCharacterClass), nameof(ChosenOneCharacterClass) };
    public override string Description => "Golems are animated statues. Their inorganic bodies make it\nhard for them to digest food properly, but they have innate\nnatural armor and can't be stunned or made to bleed. They\nalso resist poison and can see invisible creatures. Golems\ncan learn to use their armor more efficiently (at lvl 20)\nand avoid having their life force drained (at lvl 35).";

    /// <summary>
    /// Golem 98->99->100->101->End
    /// </summary>
    public override int Chart => 98;

    protected override string? RacialPowerScriptBindingKey => nameof(UseRacialPowerScript);
    protected override string GenerateNameSyllableSetBindingKey => nameof(DwarvenSyllableSet);

    protected override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (20, "stone skin", "15", ("dur", "1d20+30"), nameof(ConstitutionAbility), "You can turn your skin to stone")
    };

    protected override (string? ItemFactoryBindingKey, string SustenanceScriptsBindingKey)[] SustenanceScriptsBindings => new (string?, string)[]
    {
        (null, nameof(GolemSustenanceScript)),
    };

    public override int? ImmuneToBleedingAtLevel => 1;

    public override bool CanBeStunned => false;
}
