using System.Collections.Generic;
using System.Linq;
using MassProductionExpansion.Defs;
using PipeSystem;
using Verse;

namespace MassProductionExpansion.Implied;

public class ImpliedFabrication
{
    public static IEnumerable<PipeSystem.ProcessDef> AssemblerT2GetsFabricationBench(bool hotReload = false) {
        //Exclude recipes that have gravlite panels. Could probably have made this a reference to the exact def but oh well
        List<ThingDef> fabricationBenchRecipes =
        [
            .. DefDatabase<ThingDef>.AllDefsListForReading.Where(x =>
                (x.costStuffCount != 0 || x.costList != null) &&
                !x.IsRangedWeapon &&
                !x.defName.Contains("Gravlite") &&
                x.recipeMaker?.recipeUsers?.Contains(MPEDefOf.FabricationBench) == true &&
                !x.defName.Contains("Shell"))
        ];
        int assemblerCount = MPEDefOf.MPE_HiTechAutomatedAssembler
            .GetCompProperties<CompProperties_AdvancedResourceProcessor>()
            .processes.Count;

        foreach (ThingDef def in fabricationBenchRecipes) {
            yield return Generator.Fabrication.ProcessFromFabricationRecipe("MPE_AssemblerT2_",
                4,
                MPEDefOf.MPE_Assembler_, def, ++assemblerCount,
                MPEDefOf.MPE_HiTechAutomatedAssembler,
                hotReload);
        }
    }

    public static IEnumerable<PipeSystem.ProcessDef> WeaponsmithGetsFabricationBench(bool hotReload = false) {
        List<ThingDef> fabricationBenchRecipes =
        [
            .. DefDatabase<ThingDef>.AllDefsListForReading.Where(x =>
                (x.costStuffCount != 0 || x.costList != null) &&
                x.IsRangedWeapon &&
                x.recipeMaker?.recipeUsers?.Contains(MPEDefOf.FabricationBench) == true)
        ];
        int highestPriority = 0;
        List<ProcessDef> weaponSmithProcesses = MPEDefOf.MPE_HiTechAutomatedAssembler
            .GetCompProperties<CompProperties_AdvancedResourceProcessor>()
            .processes;
        foreach (var process in weaponSmithProcesses) {
            if (process.priorityInBillList > highestPriority) {
                highestPriority = process.priorityInBillList;
            }
        }
        highestPriority++;

        foreach (ThingDef def in fabricationBenchRecipes) {
            yield return Generator.Fabrication.ProcessFromFabricationRecipe("MPE_Wmith_",
                4,
                MPEDefOf.MPE_WSmith_, def, ++highestPriority,
                MPEDefOf.MPE_WeaponSmith,
                hotReload);
        }
    }
}