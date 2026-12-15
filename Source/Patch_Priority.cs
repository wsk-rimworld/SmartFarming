using System;
using HarmonyLib;
using RimWorld;
using Verse;
using System.Collections.Generic;
using System.Reflection.Emit;
using static SmartFarming.Mod_SmartFarming;

namespace SmartFarming
{
	//This tells the workgiver that growing is a priority-enabled job
	[HarmonyPatch(typeof(WorkGiver_Scanner), nameof(WorkGiver_Scanner.Prioritized), MethodType.Getter)]
	public static class Patch_WorkGiver_Scanner_Prioritized
	{
		public static bool Postfix(bool __result, WorkGiver_Scanner __instance)
		{
			return (agriWorkTypes.Contains(__instance.def.index)) ? true : __result;
		}
	}

	//This returns the priority value (higher = more urgent)
	[HarmonyPatch(typeof(WorkGiver_Scanner), nameof(WorkGiver_Scanner.GetPriority), new Type[] { typeof(Pawn), typeof(TargetInfo) })]
	public static class Patch_WorkGiver_Scanner_GetPriority
	{
		public static float Postfix(float __result, Pawn pawn, TargetInfo t, WorkGiver_Scanner __instance)
		{
			if (!agriWorkTypes.Contains(__instance.def.index)) return __result;

			Map map = pawn.Map;
			if (map == null || !t.Cell.InBounds(map)) return __result;
			var zone = map.zoneManager.ZoneAt(t.Cell) as Zone_Growing;

			if (zone == null) 
			{
				return 2f; //This would be a hydroponic
			}

			if (compCache.TryGetValue(map.uniqueID, out MapComponent_SmartFarming mapComp) && mapComp.growZoneRegistry.TryGetValue(zone.ID, out ZoneData zoneData))
			{
				return (float)zoneData.priority;
			}
			return __result;
		}
	}

	//This color-codes the selection edge borders to priority
	[HarmonyPatch(typeof(SelectionDrawer), nameof(SelectionDrawer.DrawSelectionBracketFor))]
	public static class Patch_DrawSelectionBracketFor
	{
		static bool Prefix(object obj) => !(obj is Zone_Growing zone && MapComponent_SmartFarming.DrawPriorityEdges(zone));
	}
}
