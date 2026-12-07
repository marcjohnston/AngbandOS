// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class SkeletonRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(SkeletonRaceItemEnhancement)),
        (10, nameof(SkeletonRaceLevel10ItemEnhancement))
    };
    public override string Title => "Skeleton";
    public override int BasePerception => 8;
    public override int MeleeToHit => 10;
    public override int RangedToHit => 0;
    public override int HitDieBonus => 10;
    public override int ExperienceFactor => 145;
    public override int BaseAge => 100;
    public override int AgeRange => 35;
    public override int InfraVision => 2;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.WarriorCharacterClass), nameof(CharacterClassesEnum.MageCharacterClass), nameof(CharacterClassesEnum.PriestCharacterClass), nameof(CharacterClassesEnum.RogueCharacterClass), nameof(CharacterClassesEnum.MonkCharacterClass), nameof(CharacterClassesEnum.MindcrafterCharacterClass), nameof(CharacterClassesEnum.HighMageCharacterClass), nameof(CharacterClassesEnum.DruidCharacterClass), nameof(CharacterClassesEnum.CultistCharacterClass), nameof(CharacterClassesEnum.ChosenOneCharacterClass) };
    public override string Description => "Skeletons are undead creatures. Being without eyes, they\nuse magical sight which can see invisible creatures. Their\nlack of flesh means that they resist poison and shards, and\ntheir life force is hard to drain. They can learn to resist\ncold (at lvl 10), and restore their life force (at lvl 30).";

    /// <summary>
    /// Skeleton 102->103->104->105->106->End
    /// </summary>
    public override int Chart => 102;
    public override string? RacialPowerScriptBindingKey => nameof(RacialPowerScriptsEnum.UseRacialPowerScript);
    public override string GenerateNameSyllableSetBindingKey => nameof(HumanSyllableSet);
    public override bool RestsTillDuskInsteadOfDawn => true;

    // Skeletons get no food sustenance
    public override (string? ItemFactoryBindingKey, string SustenanceScriptsBindingKey)[] SustenanceScriptsBindings => new (string?, string)[]
    {
        (nameof(HardBiscuitFoodItemFactory), nameof(SkeletonNonSustenanceScript)),
        (nameof(PieceOfElvishWaybreadFoodItemFactory), nameof(SkeletonNonSustenanceScript)),
        (nameof(PieceOfWarpstoneFoodItemFactory), nameof(SkeletonNonSustenanceScript)),
        (null, nameof(SkeletonDropsOntoFloorSustenanceScript)),
    };

    public override (int Chance1In, string SmashMessage)? SmashAfterConsumptionChanceAndMessage => (12, "Some of the fluid falls through your jaws!");
    public override int? ImmuneToBleedingAtLevel => 1;
    public override string ChanceOfSanityBlastImmunityExpressionText => "X+25";
    public override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (30, "restore life", "30", null, nameof(AbilitiesEnum.WisdomAbility), "You can restore lost life forces")
    };
}
