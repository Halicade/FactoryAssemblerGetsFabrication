using System.Collections.Generic;
using System.Linq;
using MassProductionExpansion.Defs;
using PipeSystem;
using RimWorld;
using Verse;

namespace MassProductionExpansion.Implied;

public class ImpliedT1WoodFurniture
{
    public static IEnumerable<PipeSystem.ProcessDef> ImpliedT1WoodFurnitureProcess(bool hotReload = false) {
        List<ThingDef> furnitureT1Wood =
        [
            .. DefDatabase<ThingDef>.AllDefsListForReading.Where(x =>
                x.stuffCategories?.Contains(StuffCategoryDefOf.Woody) == true &&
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
            yield return Generator.Furniture.ProcessFromFurnitureWoodRecipe("MPE_FurnWoodT1_",
                4,
                MPEDefOf.MPE_Furniture_, def, ++assemblerCount,
                MPEDefOf.MPE_FurnitureAssembler,
                hotReload);
        }
    }
}