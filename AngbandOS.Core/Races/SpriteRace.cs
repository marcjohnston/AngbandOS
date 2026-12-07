// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Races;

internal class SpriteRace : Race
{
    private SpriteRace(Game game) : base(game) { }
    protected override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(SpriteRaceItemEnhancement)) 
    };
    public override string Title => "Sprite";
    public override int BasePerception => 10;
    public override int MeleeToHit => -12;
    public override int RangedToHit => 0;
    public override int HitDieBonus => 7;
    public override int ExperienceFactor => 175;
    public override int BaseAge => 50;
    public override int AgeRange => 25;
    public override int InfraVision => 4;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(MageCharacterClass), nameof(PriestCharacterClass), nameof(RogueCharacterClass), nameof(RangerCharacterClass), nameof(WarriorMageCharacterClass), nameof(MindcrafterCharacterClass), nameof(HighMageCharacterClass), nameof(DruidCharacterClass), nameof(CultistCharacterClass), nameof(ChannelerCharacterClass), nameof(MysticCharacterClass) };
    public override string Description => "Sprites are tiny fairies, distantly related to elves. They\nshare their relatives' resistance to light based attacks,\nand their wings both protect them from falling damage and\nallow them to move progressively faster if unencumbered.\nSprites glow in the dark and can learn to throw fairy dust\nto send their enemies to sleep (at lvl 12).";

    /// <summary>
    /// Sprite 124->125->126->127->128->End
    /// </summary>
    public override int Chart => 124;

    protected override string? RacialPowerScriptBindingKey => nameof(UseRacialPowerScript);
    protected override string GenerateNameSyllableSetBindingKey => nameof(ElvishSyllableSet);

    protected override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (12, "sleeping dust", "12", null, nameof(IntelligenceAbility), "You can throw magic dust which induces sleep")
    };
}
