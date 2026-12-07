using System.Collections.Generic;
using System.Linq;
using MassProductionExpansion.Defs;
using PipeSystem;
using RimWorld;
using Verse;

namespace MassProductionExpansion.Implied;

public class ImpliedT1TextileFurniture
{
    public static IEnumerable<PipeSystem.ProcessDef> ImpliedT1TextileFurnitureProcess(bool hotReload = false) {
        List<ThingDef> furnitureT1Wood =
        [
            .. DefDatabase<ThingDef>.AllDefsListForReading.Where(x =>
                x.stuffCategories?.Any(catDef => catDef == StuffCategoryDefOf.Fabric || catDef == StuffCategoryDefOf.Leathery) == true &&
                x.building != null &&
                x.Minifiable &&
                x.canGenerateDefaultDesignator &&
                x.recipeMaker?.recipeUsers?.Contains(MPEDefOf.TableSculpting) != true &&
                x.costList?.Any(costList => costList.thingDef == ThingDefOf.ComponentIndustrial ||
                                            costList.thingDef == ThingDefOf.ComponentSpacer ||
                                            costList.thingDef == ThingDefOf.Steel) != true)
        ];

        int assemblerCount = MPEDefOf.MPE_FurnitureAssembler
            .GetCompProperties<CompProperties_AdvancedResourceProcessor>()
            .processes.Count;
        Log.Warning("Starting making T1 furniture");
        foreach (ThingDef def in furnitureT1Wood) {
            Log.Message("Going to make furniture " + def);
            yield return Generator.Furniture.ProcessFromFurnitureFabricRecipe("MPE_FurnFabricT1_",
                4,
                MPEDefOf.MPE_Furniture_, def, ++assemblerCount,
                MPEDefOf.MPE_FurnitureAssembler,
                hotReload);
        }
    }
}