using System.Collections.Generic;
using System.Linq;
using MassProductionExpansion.Defs;
using PipeSystem;
using Verse;

namespace MassProductionExpansion.Implied;

public class ImpliedBionics
{
    public static IEnumerable<PipeSystem.ProcessDef> ImpliedFSFBionicProcesses(bool hotReload = false) {
        List<ThingDef> FSFBionicRecipes =
        [
            .. DefDatabase<ThingDef>.AllDefsListForReading.Where(x =>
                (x.costStuffCount != 0 || x.costList != null)
                && x.recipeMaker?.recipeUsers?.Contains(MPEDefOf.FSFBionicsTable) == true &&
                !x.defName.Contains("Shell"))
        ];

        int fabricatorCount = MPEDefOf.MPE_HiTechAutomatedAssembler
            .GetCompProperties<CompProperties_AdvancedResourceProcessor>()
            .processes.Count;
        foreach (ThingDef def in FSFBionicRecipes) {
            yield return Generator.Fabrication.ProcessFromFabricationRecipe("MPE_Factory_AssemblerT1_", 4,
                MPEDefOf.MPE_Assembler_, def, ++fabricatorCount,
                MPEDefOf.MPE_HiTechAutomatedAssembler,
                hotReload);
        }
    }
}