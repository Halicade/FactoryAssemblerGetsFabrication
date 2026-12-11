using RimWorld;
using Verse;

namespace MassProductionExpansion.Defs;

[DefOf]
public class MPEDefOf
{
    public static ThingDef FabricationBench;
    public static ThingDef ElectricSmithy;
    public static ThingDef FueledSmithy;
    public static ThingDef DrugLab;
    public static ThingDef TableSculpting;

    [MayRequire("ceteam.combatextended")]
    public static StuffCategoryDef Steeled;
    
    // T1
    public static ThingDef MPE_FurnitureAssembler;
    public static ThingDef MPE_WeaponSmith;
    
    // T2
    public static ThingDef MPE_HiTechAutomatedDrillPlatform;
    public static ThingDef MPE_HiTechAutomatedSmelter;
    public static ThingDef MPE_HiTechAutomatedBiofuelRefinery;
    public static ThingDef MPE_HiTechAutomatedMasonrySaw;
    public static ThingDef MPE_HiTechAutomatedMincer;
    public static ThingDef MPE_HiTechConveyorOven;
    public static ThingDef MPE_HiTechAutomatedAssembler;
    public static ThingDef MPE_HiTechNeutroamineSynthesizer;
    public static ThingDef MPE_HiTechAutomatedAmmunitionPress;
    public static ThingDef MPE_HiTechAutoloom;
    public static ThingDef MPE_HiTechAutomatedAlloyForge;
    public static ThingDef MPE_HiTechAutomatedDistillery;
    public static ThingDef MPE_HiTechMedicineGranulator;
    public static ThingDef MPE_HiTechAutomatedMachiningBay;
    public static ThingDef MPE_HiTechAutomatedCrematorium;
    public static ThingDef MPE_HiTechWeaponSmith;

    public static ThingDef MPE_HiTechFurnitureAssembler;
    
    [MayRequire("VanillaExpanded.VCookE")]
    public static ThingDef MPE_HiTechAutomatedCannery;
    
    // T3
    
    public static ThingDef MPE_SmartAutomatedDrillPlatform;
    public static ThingDef MPE_SmartAutomatedSmelter;
    public static ThingDef MPE_SmartAutomatedBiofuelRefinery;
    public static ThingDef MPE_SmartAutomatedMasonrySaw;
    public static ThingDef MPE_SmartAutomatedMincer;
    public static ThingDef MPE_SmartConveyorOven;
    public static ThingDef MPE_SmartAutomatedAssembler;
    public static ThingDef MPE_SmartNeutroamineSynthesizer;
    public static ThingDef MPE_SmartAutomatedAmmunitionPress;
    public static ThingDef MPE_SmartAutoloom;
    public static ThingDef MPE_SmartAutomatedAlloyForge;
    public static ThingDef MPE_SmartAutomatedDistillery;
    public static ThingDef MPE_SmartMedicineGranulator;
    public static ThingDef MPE_SmartAutomatedMachiningBay;
    public static ThingDef MPE_SmartAutomatedCrematorium;
    public static ThingDef MPE_SmartFurnitureAssembler;
    public static ThingDef MPE_SmartWeaponSmith;
    [MayRequire("VanillaExpanded.VCookE")]
    public static ThingDef MPE_SmartAutomatedCannery;

    [MayRequireOdyssey] 
    public static ThingDef MPE_GravtechAssembler;
    
    
    public static ProcessorTemplateDef MPE_Assembler_;
    public static ProcessorTemplateDef MPE_Medicine_;
    public static ProcessorTemplateDef MPE_Smelter_;
    public static ProcessorTemplateDef MPE_Machining_;
    public static ProcessorTemplateDef MPE_Furniture_;
    public static ProcessorTemplateDef MPE_WSmith_;
    [MayRequireOdyssey]
    public static ProcessorTemplateDef MPE_Grav_;


    //Required so the game doesn't yell at you if not loaded
    [MayRequire("oskarpotocki.vanillavehiclesexpanded")]
    public static ThingDef VVE_GarageBench;

    [MayRequire("FrozenSnowFox.FrozenSnowFoxTweaks")]
    public static ThingDef FSFBionicsTable;

    static MPEDefOf() {
        DefOfHelper.EnsureInitializedInCtor(typeof(MPEDefOf));
    }

}