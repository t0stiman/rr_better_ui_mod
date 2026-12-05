using HarmonyLib;
using Model.Definition.Data;
using Model.Ops;
using Model.Ops.Definition;

namespace better_ui_mod.Patches;

/// <summary>
/// - consistently add a space between value and unit
/// - no comma in gallons numbers
/// Only in use on car pickables when ShowConsumablesCapacity is false 
/// </summary>
[HarmonyPatch(typeof(CarOpsExtensions), nameof(CarOpsExtensions.LoadString))]
public class CarOpsExtensions_LoadString_Patch
{
	private static void Postfix(ref string __result, Load load)
	{
		if (string.IsNullOrEmpty(__result))
		{
			return;
		}
		
		switch (load.units)
		{
			case LoadUnits.Pounds:
				__result = __result.Replace("lb", " lb").Replace("T", " T");
				break;
			case LoadUnits.Gallons:
				__result = __result.Replace(",", "");
				break;
		}
	}
}

