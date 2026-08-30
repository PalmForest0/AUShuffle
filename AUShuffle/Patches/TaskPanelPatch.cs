using AUShuffle.Core;
using HarmonyLib;

namespace AUShuffle.Patches;

[HarmonyPatch]
internal static class TaskPanelPatch
{
    [HarmonyPatch(typeof(TaskPanelBehaviour), nameof(TaskPanelBehaviour.SetTaskText))]
    [HarmonyPrefix]
    private static void TaskPanelBehaviour_SetTaskText_Prefix(ref string str)
    {
        if (!ModifierManager.Active || ModifierManager.Instance.ActiveModifiers.Count == 0)
            return;

        if (string.IsNullOrEmpty(str) || str == "None")
            return;
        
        str = ModifierManager.Instance.UpdateTaskPanelText(str);
    }
}