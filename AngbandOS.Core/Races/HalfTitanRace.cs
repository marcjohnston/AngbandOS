// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Races;

internal class HalfTitanRace : Race
{
    private HalfTitanRace(Game game) : base(game) { }
    protected override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(HalfTitanRaceItemEnhancement)) 
    };
    public override string Title => "Half Titan";
    public override int BasePerception => 8;
    public override int MeleeToHit => 25;
    public override int RangedToHit => 0;
    public override int HitDieBonus => 14;
    public override int ExperienceFactor => 255;
    public override int BaseAge => 100;
    public override int AgeRange => 30;
    public override int InfraVision => 0;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(WarriorCharacterClass), nameof(MageCharacterClass), nameof(PriestCharacterClass), nameof(PaladinCharacterClass), nameof(MonkCharacterClass), nameof(MindcrafterCharacterClass), nameof(HighMageCharacterClass), nameof(DruidCharacterClass), nameof(CultistCharacterClass) };
    public override string Description => "Half-Titans are massively strong, being descended from the\npredecessors of the gods that grew from primal chaos. This\nlegacy lets them resist damage from chaos, and half-titans\ncan learn to magically probe their foes to find out their\nstrengths and weaknesses (at lvl 35).";

    /// <summary>
    /// Half-Titan 75->20->2->3->50->51->52->53->End
    /// </summary>
    public override int Chart => 76;

    protected override string? RacialPowerScriptBindingKey => nameof(UseRacialPowerScript);
    protected override string GenerateNameSyllableSetBindingKey => nameof(HumanSyllableSet);

    protected override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (35, "probing", "20", null, nameof(IntelligenceAbility), "You can probe monsters")
    };
}
