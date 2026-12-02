// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Races;

internal class VampireRace : Race
{
    private VampireRace(Game game) : base(game) { }
    protected override (int, string)[]? ExperienceLevelAndEnhancementBindingTuples => new (int, string)[] { 
        (1, nameof(VampireRaceItemEnhancement)) 
    };
    public override string Title => "Vampire";
    public override int BasePerception => 8;
    public override int MeleeToHit => 5;
    public override int RangedToHit => 0;
    public override int HitDieBonus => 11;
    public override int ExperienceFactor => 200;
    public override int BaseAge => 100;
    public override int AgeRange => 30;
    public override int InfraVision => 5;
    public override string[] RandomSelectionAvailableCharacterClassesBindingKeys => new string[] { nameof(WarriorCharacterClass), nameof(MageCharacterClass), nameof(PriestCharacterClass), nameof(RogueCharacterClass), nameof(RangerCharacterClass), nameof(PaladinCharacterClass), nameof(WarriorMageCharacterClass), nameof(FanaticCharacterClass), nameof(MonkCharacterClass), nameof(MindcrafterCharacterClass), nameof(HighMageCharacterClass), nameof(DruidCharacterClass), nameof(CultistCharacterClass), nameof(ChannelerCharacterClass), nameof(ChosenOneCharacterClass), nameof(MysticCharacterClass) };
    public override string Description => "Vampires are powerful undead. They resist darkness, nether,\ncold, poison, and having their life force drained. Vampires\nproduce their own ethereal light in the dark, but are hurt\nby direct sunlight. They can learn to drain the life force\nfrom their foes (at lvl 2).";

    /// <summary>
    /// Vampire 113->114->115->116->117->End
    /// </summary>
    public override int Chart => 113;

    public override string RacialPowersDescription(int lvl) => lvl < 2 ? "drain life         (racial, unusable until level 2)" : "drain life         (racial, cost 1 + lvl/3, based)";
    protected override string? RacialPowerScriptBindingKey => nameof(UseRacialPowerScript);
    protected override string GenerateNameSyllableSetBindingKey => nameof(HumanSyllableSet);
    public override string[]? SelfKnowledge(int level)
    {
        if (level > 1)
        {
            return new string[] { $"You can steal life from a foe, dam. {level + Math.Max(1, level / 10)}-{level + (level * Math.Max(1, level / 10))} (cost {1 + (level / 3)})." };
        }
        return null;
    }
    public override bool RestsTillDuskInsteadOfDawn => true;

    public override bool IsBurnedBySunlight => true;

    public override bool IsDamagedByDarkness => false;

    public override void Eat(Item item)
    {
        // Vampires only get 1/10th of the food value
        Game.SetFood(Game.Food.Value + (item.NutritionalValue / 10));
        Game.MsgPrint("Mere victuals hold scant sustenance for a being such as yourself.");
        if (Game.Food.Value < Constants.PyFoodAlert)
        {
            Game.MsgPrint("Your hunger can only be satisfied with fresh blood!");
        }
    }
    public override bool OutfitsWithScrollsOfLight => true;
    public override string ChanceOfSanityBlastImmunityExpressionText => "X+25";

    /// <summary>
    /// Vampire races that are not invulnerable, do not have resistance to light and are on the town level or deeper during the daytime will take a hit when the grid tile is
    /// self-lit.
    /// </summary>
    /// <param name="processWorldEventArgs"></param>
    public override void ProcessWorld()
    {
        IBoolValue isAboveGround = Game.SingletonRepository.Get<IBoolValue>(nameof(IsAboveGroundBoolFunction));
        IBoolValue isDaytime = Game.SingletonRepository.Get<IBoolValue>(nameof(IsDaytimeBoolFunction));
        IBoolValue currentGridTileIsSelfLitBoolFunction = Game.SingletonRepository.Get<IBoolValue>(nameof(CurrentGridTileIsSelfLitBoolFunction));

        IBoolValue hasLightResistanceBoolField = Game.SingletonRepository.Get<IBoolValue>(nameof(HasLightResistanceBoolField));
        IBoolValue invulnerabilityTimer = Game.SingletonRepository.Get<IBoolValue>(nameof(InvulnerabilityTimer));

        if (!hasLightResistanceBoolField.GetBoolValue && !invulnerabilityTimer.GetBoolValue)
        {
            if (isAboveGround.GetBoolValue && isDaytime.GetBoolValue && currentGridTileIsSelfLitBoolFunction.GetBoolValue)
            {
                Game.MsgPrint("The sun's rays scorch your undead flesh!");
                Game.TakeHit(1, "sunlight");
            }

            // Are we also carrying an item that provides sunlight? If so, we take a hit as well.
            foreach (WieldSlot inventorySlot in Game.SingletonRepository.Get<WieldSlot>())
            {
                foreach (int index in inventorySlot.InventorySlots)
                {
                    Item? oPtr = Game.GetInventoryItem(index);
                    if (oPtr != null && oPtr.ProvidesSunlight)
                    {
                        string oName = oPtr.GetDescription(false);
                        Game.MsgPrint($"The {oName} scorches your undead flesh!");
                        oName = oPtr.GetDescription(true);
                        string ouch = $"wielding {oName}";
                        if (Game.InvulnerabilityTimer.Value == 0)
                        {
                            Game.TakeHit(1, ouch);
                            return;
                        }
                    }
                }
            }
        }
    }
    protected override string? DisableRegenerationConditionalBindingKey => nameof(VampireDisableRegnerationConditional);
}
