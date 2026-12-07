// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Races;

internal class TchoTchoRace : Race
{
    private TchoTchoRace(Game game) : base(game) { }
    protected override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(TchoTchoRaceItemEnhancement)) 
    };
    public override string Title => "Tcho-Tcho";
    public override int BasePerception => 7;
    public override int MeleeToHit => 12;
    public override int RangedToHit => 10;
    public override int HitDieBonus => 11;
    public override int ExperienceFactor => 120;
    public override int BaseAge => 14;
    public override int AgeRange => 8;
    public override int InfraVision => 0;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(WarriorCharacterClass), nameof(PriestCharacterClass), nameof(RogueCharacterClass), nameof(RangerCharacterClass), nameof(FanaticCharacterClass), nameof(DruidCharacterClass), nameof(ChosenOneCharacterClass), nameof(MysticCharacterClass) };
    public override string Description => "Tcho-Tchos are hairless cannibalistic near-humans who dwell\nin isolated parts of the world away from more civilised\nplaces where their dark rituals and sacrifices go unseen.\nTcho-Tchos are immune to fear, and can also learn to create\nThe Yellow Sign (at lvl 35).";

    /// <summary>
    /// Tcho-Tcho 138->139->140->141->142->End 
    /// </summary>
    public override int Chart => 138;

    protected override string? RacialPowerScriptBindingKey => nameof(UseRacialPowerScript);
    protected override string GenerateNameSyllableSetBindingKey => nameof(CthuloidSyllableSet);
    protected override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (8, "berserk", "10", null, nameof(WisdomAbility), "You can enter berserk fury")
    };
}
