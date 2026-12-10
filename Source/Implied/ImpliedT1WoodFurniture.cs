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
                x.designationCategory != null &&
                x.canGenerateDefaultDesignator &&
                x.recipeMaker?.recipeUsers?.Contains(MPEDefOf.TableSculpting) != true &&
                x.costList?.All(cost =>
                    cost.thingDef == ThingDefOf.WoodLog ||
                    cost.thingDef.thingCategories?.Contains(ThingCategoryDefOf.Textiles) == true) != false)
        ];

        int assemblerCount = MPEDefOf.MPE_FurnitureAssembler
            .GetCompProperties<CompProperties_AdvancedResourceProcessor>()
            .processes.Count;
        foreach (ThingDef def in furnitureT1Wood) {
            yield return Generator.Furniture.ProcessFromFurnitureWoodRecipe("MPE_FurnWoodT1_",
                4,
                MPEDefOf.MPE_Furniture_, def, ++assemblerCount,
                MPEDefOf.MPE_FurnitureAssembler,
                hotReload);
        }
    }
}