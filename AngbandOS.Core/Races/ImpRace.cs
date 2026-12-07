// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Races;

internal class ImpRace : Race
{
    private ImpRace(Game game) : base(game) { }
    protected override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(ImpRaceItemEnhancement)),
        (10, nameof(ImpRaceLevel10ItemEnhancement)),
        (20, nameof(ImpRaceLevel20ItemEnhancement))
    };
    public override string Title => "Imp";
    public override int BasePerception => 10;
    public override int MeleeToHit => 5;
    public override int RangedToHit => -5;
    public override int HitDieBonus => 10;
    public override int ExperienceFactor => 110;
    public override int BaseAge => 13;
    public override int AgeRange => 4;
    public override int InfraVision => 3;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(WarriorCharacterClass), nameof(MageCharacterClass), nameof(RogueCharacterClass), nameof(WarriorMageCharacterClass), nameof(FanaticCharacterClass), nameof(MonkCharacterClass), nameof(MindcrafterCharacterClass), nameof(HighMageCharacterClass), nameof(CultistCharacterClass), nameof(MysticCharacterClass) };
    public override string Description => "Imps are minor demons that have escaped their binding and\nare able to run free in the world. Imps naturally resist\nfire, and can learn to throw bolt of flame (at lvl 10),\nsee invisible creatures (at lvl 10), become completely\nimmune to fire (at lvl 20), and cast fireballs (at lvl 30).";

    /// <summary>
    /// Imp 94->95->96->97->End
    /// </summary>
    public override int Chart => 94;

    protected override string? RacialPowerScriptBindingKey => nameof(UseRacialPowerScript);
    protected override string GenerateNameSyllableSetBindingKey => nameof(AngelicSyllableSet);
    protected override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (9, "fire bolt/ball", "15", ("dam", "X"), nameof(WisdomAbility), "You can cast a Fire Ball"),
        (30, "fire bolt/ball", "15", ("dam", "X"), nameof(WisdomAbility), "You can cast a Fire Bolt")
    };
    public override string ChanceOfSanityBlastImmunityExpressionText => "100";
}
