using System.Collections.Generic;
using PipeSystem;
using RimWorld;
using Verse;

namespace MassProductionExpansion.Generator;

public class Furniture
{
    public static ProcessDef ProcessFromFurnitureWoodRecipe(string prefix, int tickMultiplier, ProcessorTemplateDef tp,
        ThingDef def, int index, ThingDef defGettingRecipes, bool hotReload = false) {
        string defName = prefix + def.defName;
        ProcessDef processDef = (hotReload
            ? (DefDatabase<ProcessDef>.GetNamed(defName, errorOnFail: false) ?? new ProcessDef())
            : new ProcessDef());
        processDef.defName = defName;
        processDef.label = tp.label.Formatted(def.label);
        processDef.description = tp.description.Formatted(def.label);
        processDef.priorityInBillList = index;
        processDef.spawnOnInteractionCell = tp.spawnOnInteractionCell;
        processDef.autoGrabFromHoppers = tp.autoGrabFromHoppers;
        processDef.autoInputSlots = tp.autoInputSlots;
        processDef.disallowMixing = tp.disallowMixing;

        float calculatedTicks = def.GetStatValueAbstract(StatDefOf.WorkToBuild);
        if (calculatedTicks <= 0) {
            calculatedTicks = 3200;
        }

        processDef.ticks = (int)(calculatedTicks * tickMultiplier);


        processDef.ingredients.Add(new ProcessDef.Ingredient
        {
            thing = ThingDefOf.WoodLog,
            countNeeded = def.costStuffCount
        });


        if (def.costList != null) {
            List<ProcessDef.Ingredient> ingredientList = [];
            foreach (var cost in def.costList) {
                if (cost.thingDef == ThingDefOf.WoodLog) {
                    processDef.ingredients[0].countNeeded += cost.count;
                }
                else {
                    ingredientList.Add(new ProcessDef.Ingredient
                    {
                        thing = cost.thingDef,
                        countNeeded = cost.count
                    });
                }
            }

            processDef.ingredients.AddRange(ingredientList);
        }

/*
        ThingCategoryDef category = null;
        if (def.stuffCategories?.Contains(StuffCategoryDefOf.Fabric) == true) {
            category = ThingCategoryDefOf.Textiles;
        }

        if (category != null) {
            processDef.ingredients.Add(new ProcessDef.Ingredient {
                thingCategory = category,
                countNeeded = def.costStuffCount
            });
        }
*/

        processDef.results =
        [
            new ProcessDef.Result
            {
                thing = def,
                count = 1
            }
        ];
        processDef.isFactoryProcess = tp.isFactoryProcess;
        processDef.autoExtract = tp.autoExtract;
        processDef.onlyGrabAndOutputToFactoryHoppers = tp.onlyGrabAndOutputToFactoryHoppers;
        processDef.useFirstIngredientAsOutputStuff = def.costStuffCount != 0;
        processDef.sustainerWhenWorking = tp.sustainerWhenWorking;
        processDef.sustainerDef = tp.sustainerDef;
        processDef.effecterWhenWorking = tp.effecterWhenWorking;
        processDef.effecterDef = tp.effecterDef;
        processDef.maxOutputCount = tp.maxOutputCount;

        if (MassProductionExpansion.ChemfuelExpandedActive &&
            processDef.ingredients.ContainsAny(x => x.thing == ThingDefOf.Chemfuel)) {
            processDef.considerBuildingCompResource = true;
        }

        if (def.researchPrerequisites != null) {
            processDef.researchPrerequisites =
            [
                .. def.researchPrerequisites
            ];
        }

        defGettingRecipes.GetCompProperties<CompProperties_AdvancedResourceProcessor>()
            .processes.Add(processDef);
        return processDef;
    }


    public static ProcessDef ProcessFromFurnitureFabricRecipe(string prefix, int tickMultiplier, ProcessorTemplateDef tp,
        ThingDef def, int index, ThingDef defGettingRecipes, bool hotReload = false) {
        string defName = prefix + def.defName;
        ProcessDef processDef = (hotReload
            ? (DefDatabase<ProcessDef>.GetNamed(defName, errorOnFail: false) ?? new ProcessDef())
            : new ProcessDef());
        processDef.defName = defName;
        processDef.label = tp.label.Formatted(def.label);
        processDef.description = tp.description.Formatted(def.label);
        processDef.priorityInBillList = index;
        processDef.spawnOnInteractionCell = tp.spawnOnInteractionCell;
        processDef.autoGrabFromHoppers = tp.autoGrabFromHoppers;
        processDef.autoInputSlots = tp.autoInputSlots;
        processDef.disallowMixing = tp.disallowMixing;

        float calculatedTicks = def.GetStatValueAbstract(StatDefOf.WorkToBuild);
        if (calculatedTicks <= 0) {
            calculatedTicks = 3200;
        }

        processDef.ticks = (int)(calculatedTicks * tickMultiplier);
        processDef.ingredients.Add(new ProcessDef.Ingredient
        {
            thingCategory = ThingCategoryDefOf.Textiles,
            countNeeded = def.costStuffCount
        });
        
        if (def.costList != null) {
            List<ProcessDef.Ingredient> ingredientList = [];
            foreach (var cost in def.costList) {

                ingredientList.Add(new ProcessDef.Ingredient
                {
                    thing = cost.thingDef,
                    countNeeded = cost.count
                });

            }

            processDef.ingredients.AddRange(ingredientList);
        }





        processDef.results =
        [
            new ProcessDef.Result
            {
                thing = def,
                count = 1
            }
        ];
        processDef.isFactoryProcess = tp.isFactoryProcess;
        processDef.autoExtract = tp.autoExtract;
        processDef.onlyGrabAndOutputToFactoryHoppers = tp.onlyGrabAndOutputToFactoryHoppers;
        processDef.useFirstIngredientAsOutputStuff = def.costStuffCount != 0;
        processDef.sustainerWhenWorking = tp.sustainerWhenWorking;
        processDef.sustainerDef = tp.sustainerDef;
        processDef.effecterWhenWorking = tp.effecterWhenWorking;
        processDef.effecterDef = tp.effecterDef;
        processDef.maxOutputCount = tp.maxOutputCount;

        if (MassProductionExpansion.ChemfuelExpandedActive &&
            processDef.ingredients.ContainsAny(x => x.thing == ThingDefOf.Chemfuel)) {
            processDef.considerBuildingCompResource = true;
        }

        if (def.researchPrerequisites != null) {
            processDef.researchPrerequisites =
            [
                .. def.researchPrerequisites
            ];
        }

        defGettingRecipes.GetCompProperties<CompProperties_AdvancedResourceProcessor>()
            .processes.Add(processDef);
        return processDef;
    }
}