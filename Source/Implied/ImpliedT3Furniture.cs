using System.Collections.Generic;
using System.Linq;
using MassProductionExpansion.Defs;
using PipeSystem;
using RimWorld;
using Verse;

namespace MassProductionExpansion.Implied;

public class ImpliedT3Furniture
{
    public static IEnumerable<PipeSystem.ProcessDef> ImpliedT3PlasteelFurnitureProcess(bool hotReload = false) {
        List<ThingDef> furnitureT1Wood =
        [
            .. DefDatabase<ThingDef>.AllDefsListForReading.Where(x =>
                x.stuffCategories?.Contains(StuffCategoryDefOf.Metallic) == true &&
                x.building != null &&
                x.Minifiable &&
                x.canGenerateDefaultDesignator &&
                x.recipeMaker?.recipeUsers?.Contains(MPEDefOf.TableSculpting) != true )
        ];

        int assemblerCount = MPEDefOf.MPE_SmartFurnitureAssembler
            .GetCompProperties<CompProperties_AdvancedResourceProcessor>()
            .processes.Count;
        Log.Warning("Starting making T3 furniture");
        float speedMultiplier = MassProductionExpansion.UltratechActive ? 1 : 1 / 6f;
        
        foreach (ThingDef def in furnitureT1Wood) {
            Log.Message("Going to make furniture " + def);
            yield return Generator.T3Furniture.ProcessFromFurniturePlasteelRecipe("MPE_FurnPlasteelT3_",
                speedMultiplier,
                MPEDefOf.MPE_Furniture_, def, ++assemblerCount,
                MPEDefOf.MPE_SmartFurnitureAssembler,
                hotReload);
        }
    }
}