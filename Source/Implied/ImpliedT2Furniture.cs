using System.Collections.Generic;
using System.Linq;
using MassProductionExpansion.Defs;
using PipeSystem;
using RimWorld;
using Verse;

namespace MassProductionExpansion.Implied;

public class ImpliedT2Furniture
{
    public static IEnumerable<PipeSystem.ProcessDef> ImpliedT2SteelFurnitureProcess(bool hotReload = false) {
        List<ThingDef> furnitureT1Wood =
        [
            .. DefDatabase<ThingDef>.AllDefsListForReading.Where(x =>
                x.stuffCategories?.Contains(StuffCategoryDefOf.Metallic) == true &&
                x.building != null &&
                x.Minifiable &&
                x.designationCategory != null &&
                x.canGenerateDefaultDesignator &&
                x.recipeMaker?.recipeUsers?.Contains(MPEDefOf.TableSculpting) != true &&
                x.costList?.All(cost =>
                    cost.thingDef == ThingDefOf.WoodLog || 
                    cost.thingDef == ThingDefOf.Steel || 
                    cost.thingDef==ThingDefOf.ComponentIndustrial ||
                    cost.thingDef.thingCategories?.Contains(ThingCategoryDefOf.Textiles) == true) != false)
        ];

        int assemblerCount = MPEDefOf.MPE_HiTechFurnitureAssembler
            .GetCompProperties<CompProperties_AdvancedResourceProcessor>()
            .processes.Count;
        foreach (ThingDef def in furnitureT1Wood) {
            yield return Generator.T2Furniture.ProcessFromFurnitureSteelRecipe("MPE_FurnSteelT2_",
                2,
                MPEDefOf.MPE_Furniture_, def, ++assemblerCount,
                MPEDefOf.MPE_HiTechFurnitureAssembler,
                hotReload);
        }
    }
}