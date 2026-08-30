using AUShuffle.Core;
using HarmonyLib;

namespace AUShuffle.Patches;

[HarmonyPatch]
internal static class ShipStatusPatches
{
    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Awake))]
    [HarmonyPostfix]
    private static void ShipStatus_Awake_Postfix(ShipStatus __instance)
    {
        ModifierManager.Initialise(__instance);
    }
    
    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Begin))]
    [HarmonyPostfix]
    private static void ShipStatus_Begin_Postfix(ShipStatus __instance)
    {
        if (!ModifierManager.Active)
            return;

        foreach (var mod in ModifierManager.Instance.ActiveModifiers)
            mod.OnShipStatusBegin(__instance);
    }
}
