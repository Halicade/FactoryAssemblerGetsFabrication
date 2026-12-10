using System.Collections.Generic;
using System.Linq;
using MassProductionExpansion.Defs;
using PipeSystem;
using Verse;

namespace MassProductionExpansion.Implied;

public class ImpliedTransfer
{
    public static void TransferToWeaponsmith(bool hotReload = false) {
        // Want to get all natural rocks. Threw some extra logic here just in case
        List<ThingDef> thingsThatDropRocks =
        [
            .. DefDatabase<ThingDef>.AllDefsListForReading.Where(x =>
                x.IsNonResourceNaturalRock &&
                x.building?.mineableThing?.deepCommonality == 0 &&
                x.building.mineableDropChance > 0
            )
        ];

        List<ProcessDef> assemblerProcesses = FactoryDefOf.VFEFactory_AutomatedMachiningBay
            .GetCompProperties<CompProperties_AdvancedResourceProcessor>()
            .processes;

        List<ProcessDef> weaponSmithProcesses = MPEDefOf.MPE_WeaponSmith
            .GetCompProperties<CompProperties_AdvancedResourceProcessor>()
            .processes;

        for (int i = assemblerProcesses.Count - 1; i >= 0; i--) {
            var process = assemblerProcesses[i];
            
            if (process.results.Count != 1) {
                continue;
            }
            if (process.results[0].thing.IsRangedWeapon) {

                process.autoInputSlots = MPEDefOf.MPE_WSmith_.autoInputSlots;
                
                weaponSmithProcesses.Add(assemblerProcesses[i]);
                assemblerProcesses.RemoveAt(i);
            }

        }

    }
}