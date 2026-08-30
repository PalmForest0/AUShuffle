using System;
using System.Collections;
using AUShuffle.Core;
using HarmonyLib;
using Reactor.Utilities;
using UnityEngine;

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
        if(!ModifierManager.Active)
            return;
        
        if (AmongUsClient.Instance.AmHost)
        {
            ModifierManager.RpcSelectModifiers(__instance, Environment.TickCount, ModifierManager.Instance.ActiveModifierCount);
        }

        Coroutines.Start(CoModifiersShipStatusBegin(__instance));
    }

    private static IEnumerator CoModifiersShipStatusBegin(ShipStatus ship)
    {
        yield return new WaitUntil((Func<bool>) (() => ModifierManager.Active && ModifierManager.Instance.ActiveModifierCount > 0));
        
        foreach (var mod in ModifierManager.Instance!.ActiveModifiers)
            mod.OnShipStatusBegin(ship);
    }
}
