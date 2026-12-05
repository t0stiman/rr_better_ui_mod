using HarmonyLib;
using Model.Definition.Data;
using Model.Ops;
using Model.Ops.Definition;
using RollingStock;

namespace better_ui_mod.Patches;

/// <summary>
/// Show capacity on tenders, freight wagons and diesel locomotives
/// Contains contributions by Kakashi Hatake and Percival Binglebottom
/// </summary>
[HarmonyPatch(typeof(CarPickable), nameof(CarPickable.TooltipText))]
public class CarPickable_TooltipText_Patch
{
	private static void Postfix(ref string __result, CarPickable __instance)
	{
		if (!ModEntryPoint.MySettings!.ShowComsumablesCapacity)
		{
			return;
		}

		foreach ((LoadSlot slot, int index) displayOrderLoadSlot in __instance.car.Definition.DisplayOrderLoadSlots())
		{
			LoadSlot slot = displayOrderLoadSlot.slot;
			CarLoadInfo? loadInfo = __instance.car.GetLoadInfo(displayOrderLoadSlot.index);
			if (!loadInfo.HasValue)
			{
				continue;
			}
			
			Load load = CarLoadLibrary.GetLoad(loadInfo.Value.LoadId);
			if (load == null)
			{
				continue;
			}
			
			var quantity = loadInfo.Value.Quantity;
			
			// max capacity is shown when car isn't empty or full
			if (quantity == 0 || quantity >= slot.MaximumCapacity)
			{
				continue;
			}
			
			string unitText = Stuff.UnitToText(load.units);
			string capacityText = Stuff.GetCapacityText(load.units, slot.MaximumCapacity);
			
			__result = __result.Replace($"{unitText} {load.description}", $"/ {capacityText} {unitText} {load.description}");
		}
	}
}
