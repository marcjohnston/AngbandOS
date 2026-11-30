// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core.Scripts;

internal class SelfKnowledgeScript : Script, IScript, ICastSpellScript, IEatOrQuaffScript
{
    private SelfKnowledgeScript(Game game) : base(game) { }

    public void ExecuteCastSpellScript(Spell spell)
    {
        ExecuteScript();
    }

    /// <summary>
    /// Executes the script.
    /// </summary>
    /// <returns></returns>
    public void ExecuteScript()
    {
        int infoCount = 0;
        string[] info = new string[128];
        EffectiveAttributeSet inventoryCharacteristics = new EffectiveAttributeSet(Game);
        for (int k = InventorySlotEnum.MeleeWeapon; k < InventorySlotEnum.Total; k++)
        {
            Item? oPtr = Game.GetInventoryItem(k);
            if (oPtr != null)
            {
                inventoryCharacteristics.MergeAttributeSet(oPtr.EffectiveAttributeSet.ToReadOnly());
            }
        }
        string[]? selfKnowledgeInfo = Game.Race.SelfKnowledge(Game.ExperienceLevel.Value);
        if (selfKnowledgeInfo != null)
        {
            foreach (string infoLine in selfKnowledgeInfo)
            {
                info[infoCount++] = infoLine;
            }
        }
        string[] mutations = Game.GetMutationList();
        if (mutations.Length > 0)
        {
            foreach (string m in mutations)
            {
                info[infoCount++] = m;
            }
        }
        if (Game.BlindnessTimer.Value != 0)
        {
            info[infoCount++] = "You cannot see.";
        }
        if (Game.ConfusionTimer.Value != 0)
        {
            info[infoCount++] = "You are confused.";
        }
        if (Game.FearTimer.Value != 0)
        {
            info[infoCount++] = "You are terrified.";
        }
        if (Game.BleedingTimer.Value != 0)
        {
            info[infoCount++] = "You are bleeding.";
        }
        if (Game.StunTimer.Value != 0)
        {
            info[infoCount++] = "You are stunned.";
        }
        if (Game.PoisonTimer.Value != 0)
        {
            info[infoCount++] = "You are poisoned.";
        }
        if (Game.HallucinationsTimer.Value != 0)
        {
            info[infoCount++] = "You are hallucinating.";
        }
        if (Game.HasAggravation)
        {
            info[infoCount++] = "You aggravate monsters.";
        }
        if (Game.HasRandomTeleport)
        {
            info[infoCount++] = "Your position is very uncertain.";
        }
        if (Game.BlessingTimer.Value != 0)
        {
            info[infoCount++] = "You feel rightous.";
        }
        if (Game.HeroismTimer.Value != 0)
        {
            info[infoCount++] = "You feel heroic.";
        }
        if (Game.SuperheroismTimer.Value != 0)
        {
            info[infoCount++] = "You are in a battle rage.";
        }
        if (Game.ProtectionFromEvilTimer.Value != 0)
        {
            info[infoCount++] = "You are protected from evil.";
        }
        if (Game.StoneskinTimer.Value != 0)
        {
            info[infoCount++] = "You are protected by a mystic shield.";
        }
        if (Game.InvulnerabilityTimer.Value != 0)
        {
            info[infoCount++] = "You are temporarily invulnerable.";
        }
        if (Game.EtherealnessTimer.Value != 0)
        {
            info[infoCount++] = "You are temporarily incorporeal.";
        }
        if (Game.HasConfusingTouch)
        {
            info[infoCount++] = "Your hands are glowing dull red.";
        }
        if (Game.IsSearching)
        {
            info[infoCount++] = "You are looking around very carefully.";
        }
        if (Game.SpareSpellSlots.Value != 0)
        {
            info[infoCount++] = "You can learn some spells/prayers.";
        }
        if (Game.WordOfRecallDelay != 0)
        {
            info[infoCount++] = "You will soon be recalled.";
        }
        if (Game.InfraVisionRange != 0)
        {
            info[infoCount++] = "Your eyes are sensitive to infrared light.";
        }
        if (Game.HasSeeInvisibility)
        {
            info[infoCount++] = "You can see invisible creatures.";
        }
        if (Game.HasFeatherFall)
        {
            info[infoCount++] = "You can fly.";
        }
        if (Game.HasFreeAction)
        {
            info[infoCount++] = "You have free action.";
        }
        if (Game.HasRegeneration)
        {
            info[infoCount++] = "You regenerate quickly.";
        }
        if (Game.HasSlowDigestion)
        {
            info[infoCount++] = "Your appetite is small.";
        }
        if (Game.HasTelepathy)
        {
            info[infoCount++] = "You have ESP.";
        }
        if (Game.HasHoldLife)
        {
            info[infoCount++] = "You have a firm hold on your life force.";
        }
        if (Game.HasReflection)
        {
            info[infoCount++] = "You reflect arrows and bolts.";
        }
        if (Game.HasFireSheath)
        {
            info[infoCount++] = "You are surrounded with a fiery aura.";
        }
        if (Game.HasElectricitySheath)
        {
            info[infoCount++] = "You are surrounded with electricity.";
        }
        if (Game.HasAntiMagic)
        {
            info[infoCount++] = "You are surrounded by an anti-magic shell.";
        }
        if (Game.HasAntiTeleport)
        {
            info[infoCount++] = "You cannot teleport.";
        }
        if (Game.CharacterClass.AttributeSet.GetInt(nameof(GlowRadiusAttribute)) > 0 || Game.Race.AttributeSet.GetInt(nameof(GlowRadiusAttribute)) > 0)
        {
            info[infoCount++] = "Your skin glows in the dark.";
        }
        if (Game.HasAcidImmunity)
        {
            info[infoCount++] = "You are completely immune to acid.";
        }
        else if (Game.HasAcidResistance && Game.AcidResistanceTimer.Value != 0)
        {
            info[infoCount++] = "You resist acid exceptionally well.";
        }
        else if (Game.HasAcidResistance || Game.AcidResistanceTimer.Value != 0)
        {
            info[infoCount++] = "You are resistant to acid.";
        }
        if (Game.HasLightningImmunity)
        {
            info[infoCount++] = "You are completely immune to lightning.";
        }
        else if (Game.HasLightningResistance)
        {
            if (Game.LightningResistanceTimer.Value != 0)
            {
                info[infoCount++] = "You resist lightning exceptionally well.";
            }
            else
            {
                info[infoCount++] = "You are resistant to lightning.";
            }
        }
        if (Game.HasFireImmunity)
        {
            info[infoCount++] = "You are completely immune to fire.";
        }
        else if (Game.HasFireResistance && Game.FireResistanceTimer.Value != 0)
        {
            info[infoCount++] = "You resist fire exceptionally well.";
        }
        else if (Game.HasFireResistance)
        {
            info[infoCount++] = "You are resistant to fire.";
        }
        if (Game.HasColdImmunity)
        {
            info[infoCount++] = "You are completely immune to cold.";
        }
        else if (Game.HasColdResistance && Game.ColdResistanceTimer.Value != 0)
        {
            info[infoCount++] = "You resist cold exceptionally well.";
        }
        else if (Game.HasColdResistance || Game.ColdResistanceTimer.Value != 0)
        {
            info[infoCount++] = "You are resistant to cold.";
        }
        if (Game.HasPoisonResistance && Game.PoisonResistanceTimer.Value != 0)
        {
            info[infoCount++] = "You resist poison exceptionally well.";
        }
        else if (Game.HasPoisonResistance || Game.PoisonResistanceTimer.Value != 0)
        {
            info[infoCount++] = "You are resistant to poison.";
        }
        if (Game.HasLightResistance.GetBoolValue)
        {
            info[infoCount++] = "You are resistant to bright light.";
        }
        if (Game.HasDarkResistance)
        {
            info[infoCount++] = "You are resistant to darkness.";
        }
        if (Game.HasConfusionResistance)
        {
            info[infoCount++] = "You are resistant to confusion.";
        }
        if (Game.HasSoundResistance)
        {
            info[infoCount++] = "You are resistant to sonic attacks.";
        }
        if (Game.HasDisenchantResistance)
        {
            info[infoCount++] = "You are resistant to disenchantment.";
        }
        if (Game.HasChaosResistance)
        {
            info[infoCount++] = "You are resistant to chaos.";
        }
        if (Game.HasShardResistance)
        {
            info[infoCount++] = "You are resistant to blasts of shards.";
        }
        if (Game.HasNexusResistance)
        {
            info[infoCount++] = "You are resistant to nexus attacks.";
        }
        if (Game.HasNetherResistance)
        {
            info[infoCount++] = "You are resistant to nether forces.";
        }
        if (Game.HasFearResistance)
        {
            info[infoCount++] = "You are completely fearless.";
        }
        if (Game.HasBlindnessResistance)
        {
            info[infoCount++] = "Your eyes are resistant to blindness.";
        }
        if (Game.HasSustainStrength)
        {
            info[infoCount++] = "Your strength is sustained.";
        }
        if (Game.HasSustainIntelligence)
        {
            info[infoCount++] = "Your intelligence is sustained.";
        }
        if (Game.HasSustainWisdom)
        {
            info[infoCount++] = "Your wisdom is sustained.";
        }
        if (Game.HasSustainConstitution)
        {
            info[infoCount++] = "Your constitution is sustained.";
        }
        if (Game.HasSustainDexterity)
        {
            info[infoCount++] = "Your dexterity is sustained.";
        }
        if (Game.HasSustainCharisma)
        {
            info[infoCount++] = "Your charisma is sustained.";
        }
        if (inventoryCharacteristics.Strength > 0)
        {
            info[infoCount++] = "Your strength is affected by your equipment.";
        }
        if (inventoryCharacteristics.Intelligence > 0)
        {
            info[infoCount++] = "Your intelligence is affected by your equipment.";
        }
        if (inventoryCharacteristics.Wisdom > 0)
        {
            info[infoCount++] = "Your wisdom is affected by your equipment.";
        }
        if (inventoryCharacteristics.Dexterity > 0)
        {
            info[infoCount++] = "Your dexterity is affected by your equipment.";
        }
        if (inventoryCharacteristics.Constitution > 0)
        {
            info[infoCount++] = "Your constitution is affected by your equipment.";
        }
        if (inventoryCharacteristics.Charisma > 0)
        {
            info[infoCount++] = "Your charisma is affected by your equipment.";
        }
        if (inventoryCharacteristics.Stealth > 0)
        {
            info[infoCount++] = "Your stealth is affected by your equipment.";
        }
        if (inventoryCharacteristics.Search > 0)
        {
            info[infoCount++] = "Your searching ability is affected by your equipment.";
        }
        if (inventoryCharacteristics.Infravision > 0)
        {
            info[infoCount++] = "Your infravision is affected by your equipment.";
        }
        if (inventoryCharacteristics.Tunnel > 0)
        {
            info[infoCount++] = "Your digging ability is affected by your equipment.";
        }
        if (inventoryCharacteristics.Speed > 0)
        {
            info[infoCount++] = "Your speed is affected by your equipment.";
        }
        if (inventoryCharacteristics.Attacks > 0)
        {
            info[infoCount++] = "Your attack speed is affected by your equipment.";
        }
        Item? meleeItem = Game.GetInventoryItem(InventorySlotEnum.MeleeWeapon);
        if (meleeItem != null)
        {
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(BlessedAttribute)).Get())
            {
                info[infoCount++] = "Your weapon has been blessed by the gods.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(ChaoticAttribute)).Get())
            {
                info[infoCount++] = "Your weapon is branded with the Yellow Sign.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(ImpactAttribute)).Get())
            {
                info[infoCount++] = "The impact of your weapon can cause earthquakes.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<SummationEffectiveAttributeValue>(nameof(Vorpal1InChanceAttribute)).Get() > 0)
            {
                info[infoCount++] = "Your weapon is very sharp.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(VampiricAttribute)).Get())
            {
                info[infoCount++] = "Your weapon drains life from your foes.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(BrandAcidAttribute)).Get())
            {
                info[infoCount++] = "Your weapon melts your foes.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(BrandElecAttribute)).Get())
            {
                info[infoCount++] = "Your weapon shocks your foes.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(BrandFireAttribute)).Get())
            {
                info[infoCount++] = "Your weapon burns your foes.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(BrandColdAttribute)).Get())
            {
                info[infoCount++] = "Your weapon freezes your foes.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(BrandPoisAttribute)).Get())
            {
                info[infoCount++] = "Your weapon poisons your foes.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(SlayAnimalAttribute)).Get())
            {
                info[infoCount++] = "Your weapon strikes at animals with extra force.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(SlayEvilAttribute)).Get())
            {
                info[infoCount++] = "Your weapon strikes at evil with extra force.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(SlayUndeadAttribute)).Get())
            {
                info[infoCount++] = "Your weapon strikes at undead with holy wrath.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(SlayDemonAttribute)).Get())
            {
                info[infoCount++] = "Your weapon strikes at demons with holy wrath.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(SlayOrcAttribute)).Get())
            {
                info[infoCount++] = "Your weapon is especially deadly against orcs.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(SlayTrollAttribute)).Get())
            {
                info[infoCount++] = "Your weapon is especially deadly against trolls.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<BitwiseOrEffectiveAttributeValue>(nameof(SlayGiantAttribute)).Get())
            {
                info[infoCount++] = "Your weapon is especially deadly against giants.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<SummationEffectiveAttributeValue>(nameof(SlayDragonAttribute)).Get() > 1)
            {
                info[infoCount++] = "Your weapon is especially deadly against dragons.";
            }
            if (meleeItem.EffectiveAttributeSet.Get<SummationEffectiveAttributeValue>(nameof(SlayDragonAttribute)).Get() > 3)
            {
                info[infoCount++] = "Your weapon is a great bane of dragons.";
            }
        }
        ScreenBuffer savedScreen = Game.Screen.Clone();
        for (int k = 1; k < 24; k++)
        {
            Game.Screen.PrintLine("", k, 13);
        }
        Game.Screen.PrintLine("     Your Attributes:", 1, 15);
        int row, infoIndex;
        for (row = 2, infoIndex = 0; infoIndex < infoCount; infoIndex++)
        {
            Game.Screen.PrintLine(info[infoIndex], row++, 15);
            if (row == 22 && infoIndex + 1 < infoCount)
            {
                Game.Screen.PrintLine("-- more --", row, 15);
                Game.GetAndRecordKeystroke();
                for (; row > 2; row--)
                {
                    Game.Screen.PrintLine("", row, 15);
                }
            }
        }
        Game.Screen.PrintLine("[Press any key to continue]", row, 13);
        Game.GetAndRecordKeystroke();
        Game.Screen.Restore(savedScreen);
    }

    /// <summary>
    /// Executes the script and returns true because the action is always noticed.
    /// </summary>
    /// <returns></returns>
    public IdentifiedResultEnum ExecuteEatOrQuaffScript()
    {
        // Self knowledge gives you information about yourself
        Game.MsgPrint("You begin to know yourself a little better...");
        Game.MsgPrint(string.Empty);
        ExecuteScript();
        return IdentifiedResultEnum.True;
    }
    public string LearnedDetails => "";
}
