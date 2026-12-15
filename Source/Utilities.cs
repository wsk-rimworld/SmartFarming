using RimWorld;
using Verse;

namespace SmartFarming;

public class Utilities
{
    // Stands in for PlantUtility.GrowthSeasonNow in WorkGiver_GrowerSow.JobOnCell.
    public static bool SowSeasonNow(IntVec3 c, Map map, ThingDef plantDef)
    {
        if (map.zoneManager.ZoneAt(c) is Zone_Growing zone &&
            Mod_SmartFarming.compCache.TryGetValue(map.uniqueID, out MapComponent_SmartFarming comp) &&
            comp.growZoneRegistry.TryGetValue(zone.ID, out ZoneData zoneData))
        {
            switch (zoneData.sowMode)
            {
                case ZoneData.SowMode.Off:
                    return false;
                case ZoneData.SowMode.Force:
                    return c.GetRoomOrAdjacent(map, RegionType.Set_All) != null;
                case ZoneData.SowMode.Smart when !c.Roofed(map):
                    return zoneData.alwaysSow || zoneData.minHarvestDayForNewlySown > -1;
            }
        }

        return PlantUtility.GrowthSeasonNow(c, map, plantDef);
    }
}
