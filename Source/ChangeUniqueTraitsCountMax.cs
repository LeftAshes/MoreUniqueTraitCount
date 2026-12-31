using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace MoreUniqueTraitCount;

public sealed class TraitCountSettings : ModSettings
{
    public const int MinLimit = 3;
    public const int DefaultCount = 5;
    public const int MaxLimit = 10;
    public int minimum = 1;
    public int count = DefaultCount;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref count, "maxTraitCount", DefaultCount);
        Scribe_Values.Look(ref minimum, "minTraitCount", 1);
        Normalize();
    }

    internal void Normalize()
    {
        count = System.Math.Clamp(count, MinLimit, MaxLimit);
        minimum = System.Math.Clamp(minimum, 1, count);
    }
}

public sealed class MoreUniqueTraitCountMod : Mod
{
    internal static TraitCountSettings Settings;

    public MoreUniqueTraitCountMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<TraitCountSettings>();
        try
        {
            new Harmony("DoTan.MoreUniqueTraitCount").PatchAll(typeof(MoreUniqueTraitCountMod).Assembly);
        }
        catch (System.Exception error)
        {
            Log.Error($"[MoreUniqueTraitCount] Could not patch InitializeTraits. Check game and mod versions. {error}");
        }
    }

    public override string SettingsCategory() => "More Unique Trait Count";

    public override void DoSettingsWindowContents(Rect inRect)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);
        listing.Label("DoTan_MUT_Min".Translate(Settings.minimum));
        Settings.minimum = (int)System.Math.Round(listing.Slider(Settings.minimum, 1, TraitCountSettings.MaxLimit));
        Settings.count = System.Math.Max(Settings.minimum, Settings.count);
        listing.Label("DoTan_MUT_Count".Translate(Settings.count));
        Settings.count = (int)System.Math.Round(listing.Slider(Settings.count, TraitCountSettings.MinLimit, TraitCountSettings.MaxLimit));
        listing.Gap(10f);
        if (listing.ButtonText("DoTan_MUT_Reset".Translate(TraitCountSettings.DefaultCount)))
        {
            Settings.minimum = 1;
            Settings.count = TraitCountSettings.DefaultCount;
        }
        Settings.Normalize();
        listing.Label("DoTan_MUT_Range".Translate(Settings.minimum, Settings.count));
        listing.Gap(10f);
        listing.Label("DoTan_MUT_Help".Translate());
        listing.End();
    }
}

[HarmonyPatch(typeof(CompUniqueWeapon), "InitializeTraits")]
internal static class ChangeTraitRange
{
    private static IntRange ConfiguredRange()
    {
        int count = MoreUniqueTraitCountMod.Settings?.count ?? TraitCountSettings.DefaultCount;
        return new IntRange(MoreUniqueTraitCountMod.Settings?.minimum ?? 1, count);
    }

    // Keep the game's seeded random selection and compatibility checks intact.
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var original = AccessTools.Field(typeof(CompUniqueWeapon), "NumTraitsRange");
        var configuredRange = AccessTools.Method(typeof(ChangeTraitRange), nameof(ConfiguredRange));
        bool replaced = false;
        foreach (var instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Ldsfld && Equals(instruction.operand, original))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = configuredRange;
                replaced = true;
            }
            yield return instruction;
        }
        if (!replaced)
            Log.Warning("[MoreUniqueTraitCount] No trait range found in InitializeTraits.");
    }
}
