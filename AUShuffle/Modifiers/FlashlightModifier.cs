using AUShuffle.Core;
using HarmonyLib;
using UnityEngine;

namespace AUShuffle.Modifiers;

[HarmonyPatch]
internal sealed class FlashlightModifier : BaseModifier
{
    public override string Name { get; } = "Flashlights";
    public override string Description { get; } = "Enables flashlight vision mode.";
    
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.IsFlashlightEnabled))]
    [HarmonyPrefix]
    private static bool PlayerControl_IsFlashlight_Enabled_Prefix(ref bool __result)
    {
        if (!ModifierManager.HasActiveModifier<FlashlightModifier>())
            return true;
        
        __result = true;
        return false;
    }
    
    [HarmonyPatch(typeof(LightSource), nameof(LightSource.SetupLightingForGameplay))]
    private static void Prefix(LightSource __instance, ref bool enableFlashlight, ref float flashlightSize, Transform touchFlashlightTarget)
    {
        if (!ModifierManager.HasActiveModifier<FlashlightModifier>())
            return;
        
        enableFlashlight = true;
        flashlightSize = 0.15f;
    }
}