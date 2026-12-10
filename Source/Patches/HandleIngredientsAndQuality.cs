using System;
using HarmonyLib;
using MassProductionExpansion.Defs;
using MassProductionExpansion.ModExtension;
using PipeSystem;
using RimWorld;
using Verse;

namespace MassProductionExpansion.Patches;

[HarmonyPatch(typeof(Process), "ApplyIngredientsAndQuality")]
public static class HandleIngredientsAndQuality
{
    [HarmonyPostfix]
    public static void IncreaseQualityPostFix(Thing outThing, Process __instance) {
        var itemQuality = outThing.TryGetComp<CompQuality>();
        if (itemQuality == null) {
            return;
        }
        // Can this be null? I have no idea. But the thing is long enough I'm not taking a chance
        var qualityChanger = __instance?.advancedProcessor?.parent?.def?.GetModExtension<QualityChanger>();
        if (qualityChanger == null) {
            return;
        }
        itemQuality.SetQuality(qualityChanger.qualityCategory, null);
    }
}