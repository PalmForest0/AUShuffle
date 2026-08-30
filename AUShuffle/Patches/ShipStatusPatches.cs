using System;
using AUShuffle.Core;
using HarmonyLib;

namespace AUShuffle.Patches;

[HarmonyPatch]
internal static class ShipStatusPatche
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
        if(!ModifierManager.Active)
            return;
        
        if (AmongUsClient.Instance.AmHost)
        {
            ModifierManager.RpcSelectModifiers(__instance, Environment.TickCount, ModifierManager.Instance.ActiveModifierCount);
        }

        foreach (var mod in ModifierManager.Instance.ActiveModifiers)
            mod.OnShipStatusBegin(__instance);
    }
}
