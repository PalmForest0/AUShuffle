using AUShuffle.Core;
using HarmonyLib;

namespace AUShuffle.Patches;

[HarmonyPatch]
internal static class IntroCutscenePatches
{
    [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.Destroy))]
    [HarmonyPostfix]
    private static void IntroCutscene_Destroy_Postfix(IntroCutscene __instance)
    {
        ModifierManager.Initialise();
    }
}
