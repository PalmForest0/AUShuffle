using System.Collections.Generic;
using AUShuffle.Core;
using System.Linq;
using UnityEngine;

namespace AUShuffle.Modifiers;

internal sealed class TaskShuffleModifier : BaseModifier
{
    public override string Name { get; } = "Task Shuffle";
    public override string Description { get; } = "Shuffles the console locations of most tasks on the map.";
    public override Color Color { get; } = Color.yellow;

    private static readonly TaskTypes[] ExceptedTaskTypes =
    [
        TaskTypes.RestoreOxy,
        TaskTypes.ResetReactor,
        TaskTypes.FixComms,
        TaskTypes.FixLights,
        TaskTypes.SubmitScan
    ];

    public override void OnShipStatusBegin(ShipStatus ship)
    {
        
        var consoles = ship.AllConsoles.Where(IsValidTaskConsole).ToList();
        var swapped = consoles.Select(c => (c.TaskTypes, c.ValidTasks, c.ConsoleId, c.Room)).ToList();

        // Fisher-Yates shuffle to swap the data of all consoles
        for (int i = swapped.Count - 1; i > 0; i--)
        {
            int j = ModifierManager.Random.Next(i + 1);
            (swapped[i], swapped[j]) = (swapped[j], swapped[i]);
        }

        // Assign the shuffled data back to the consoles
        for (int i = 0; i < consoles.Count; i++)
        {
            consoles[i].TaskTypes = swapped[i].TaskTypes;
            consoles[i].ValidTasks = swapped[i].ValidTasks;
            consoles[i].ConsoleId = swapped[i].ConsoleId;
            consoles[i].Room = swapped[i].Room;
        }
    }

    private static bool IsValidTaskConsole(Console console)
        => (console.TaskTypes.Count > 0 || console.ValidTasks.Count > 0) &&
           !console.TaskTypes.Any(ExceptedTaskTypes.Contains);
}