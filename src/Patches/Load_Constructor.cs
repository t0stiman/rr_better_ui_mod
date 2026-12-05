using HarmonyLib;
using Model.Definition.Data;
using Model.Ops;
using Model.Ops.Definition;

namespace better_ui_mod.Patches;

/// <summary>
/// Lowercase units
/// </summary>
[HarmonyPatch(
	typeof(Load), 
	MethodType.Constructor,  
	new[] { typeof(string), typeof(string), typeof(LoadUnits), typeof(float), typeof(float), typeof(bool), typeof(float), typeof(CarTypeFilter) }
)]
public class Load_Constructor_Patch
{
	private static void Prefix(ref string description)
	{
		description = description.ToLowerInvariant();
	}
}
