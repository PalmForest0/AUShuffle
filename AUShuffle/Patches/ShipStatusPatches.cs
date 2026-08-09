using HarmonyLib;
using System;
using System.Linq;

namespace AUShuffle.Patches;

[HarmonyPatch]
internal static class ShipStatusPatches
{
    private static readonly Random Random = new Random();

    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Begin))]
    [HarmonyPostfix]
    private static void ShipStatus_Begin_Postfix(ShipStatus __instance)
    {
        var consoles = __instance.AllConsoles.Where(IsValidTaskConsole).ToList();
        var swapped = consoles.Select(c => (c.TaskTypes, c.ValidTasks, c.ConsoleId)).ToList();

        // Fisher-Yates shuffle to swap all the console datas
        for (int i = swapped.Count - 1; i > 0; i--)
        {
            int j = Random.Next(i + 1);
            (swapped[i], swapped[j]) = (swapped[j], swapped[i]);
        }

        // Assign the shuffled data back to the consoles
        for (int i = 0; i < consoles.Count; i++)
        {
            consoles[i].TaskTypes = swapped[i].TaskTypes;
            consoles[i].ValidTasks = swapped[i].ValidTasks;
            consoles[i].ConsoleId = swapped[i].ConsoleId;
        }
    }


    private static readonly TaskTypes[] ExceptedTaskTypes =
    [
        TaskTypes.RestoreOxy,
        TaskTypes.ResetReactor,
        TaskTypes.FixComms,
        TaskTypes.FixLights,
        TaskTypes.SubmitScan
    ];

    private static bool IsValidTaskConsole(Console console)
        => (console.TaskTypes.Count > 0 || console.ValidTasks.Count > 0) && !console.TaskTypes.Any(ExceptedTaskTypes.Contains);
}
