// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.GamePacks.Cthangband;

public class SpectreRace : RaceGameConfiguration
{
    public override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(SpectreRaceItemEnhancement)),
        (35, nameof(SpectreRaceLevel35ItemEnhancement))
    };
    public override string Title => "Spectre";
    public override int BasePerception => 14;
    public override int MeleeToHit => -15;
    public override int RangedToHit => -5;
    public override int HitDieBonus => 7;
    public override int ExperienceFactor => 180;
    public override int BaseAge => 100;
    public override int AgeRange => 30;
    public override int InfraVision => 5;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(CharacterClassesEnum.MageCharacterClass), nameof(CharacterClassesEnum.PriestCharacterClass), nameof(CharacterClassesEnum.RogueCharacterClass), nameof(CharacterClassesEnum.WarriorMageCharacterClass), nameof(CharacterClassesEnum.MonkCharacterClass), nameof(CharacterClassesEnum.MindcrafterCharacterClass), nameof(CharacterClassesEnum.HighMageCharacterClass), nameof(CharacterClassesEnum.DruidCharacterClass), nameof(CharacterClassesEnum.CultistCharacterClass), nameof(CharacterClassesEnum.ChosenOneCharacterClass) };
    public override string Description => "Spectres are ethereal and they can pass through walls and\nother obstacles. They resist nether, attacks, poison, and\ncold; and they need little food. They also resist having\ntheir life force drained and can see invisible creatures.\nFinally, they glow with their own light, can learn to\nscare monsters (at lvl 4) and gain telepathy (at lvl 35).";

    /// <summary>
    /// Spectre 118->119->134->120->121->122->123->End
    /// </summary>
    public override int Chart => 118;

    public override string? RacialPowerScriptBindingKey => nameof(RacialPowerScriptsEnum.UseRacialPowerScript);
    public override string GenerateNameSyllableSetBindingKey => nameof(HumanSyllableSet);

    public override (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedOnAbilityBindingKey, string SelfKnowledgeMessage)[]? RacialPowerDescriptionBindings => new (int Level, string ShortTitle, string CostExpressionText, (string Name, string ExpressionText)? Effect, string? BasedAbilityBindingKey, string SelfKnowledgeMessage)[]
    {
        (4, "scare monster", "3", null, nameof(AbilitiesEnum.IntelligenceAbility), "You can wail to terrify your enemies")
    };
    public override bool RestsTillDuskInsteadOfDawn => true;
    public override (string? ItemFactoryBindingKey, string SustenanceScriptsBindingKey)[] SustenanceScriptsBindings => new (string?, string)[]
    {
        (null, nameof(SpectreSustenanceScript)),
    };
    public override int? ImmuneToBleedingAtLevel => 1;

    public override bool NegatesNetherResistance => true;

    public override bool ProjectingNetherRestoresHealth => true;

    public override bool OutfitsWithScrollsOfLight => true;
    public override string ChanceOfSanityBlastImmunityExpressionText => "X+25";
}
