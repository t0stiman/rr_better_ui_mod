using HarmonyLib;
using RollingStock;

namespace better_ui_mod.Patches;

/// <summary>
/// show capacity on coaling towers and diesel refueling stands
/// </summary>
[HarmonyPatch(typeof(IndustryContentHoverable), nameof(IndustryContentHoverable.TooltipText))]
public class IndustryContentHoverable_TooltipText_Patch
{
	private static void Postfix(ref string __result, IndustryContentHoverable __instance)
	{
		if (!ModEntryPoint.MySettings!.ShowComsumablesCapacity)
		{
			return;
		}

		var storage = __instance.industry.Storage;
		foreach (var load in storage.Loads())
		{
			if (!__instance.industry.TryGetStorageCapacity(load, out float capacity))
			{
				ModEntryPoint.Error($"{nameof(IndustryContentHoverable_TooltipText_Patch)}: can't get capacity for id {load.id}");
				continue;
			}
			
			var quantity = storage.QuantityInStorage(load);
			
			// max capacity is shown when the thing isn't empty or full
			if (quantity == 0 || quantity >= capacity)
			{
				continue;
			}
			
			var unit = Stuff.UnitToText(load.units);
			var capacityText = Stuff.GetCapacityText(load.units, capacity);
			
			__result = __result.Replace($"{unit} {load.description}", $"/ {capacityText} {unit} {load.description}");
		}
	}
}
