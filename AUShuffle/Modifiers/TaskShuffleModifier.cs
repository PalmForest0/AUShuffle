using System;
using System.Collections;
using System.Collections.Generic;
using AUShuffle.Core;
using System.Linq;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using UnityEngine;
using Random = System.Random;

namespace AUShuffle.Modifiers;

internal sealed class TaskShuffleModifier : BaseModifier
{
    public override string Name { get; } = "Task Shuffle";
    public override string Description { get; } = "Shuffles the console locations of most tasks on the map.";

    private static readonly TaskTypes[] ExceptedTaskTypes =
    [
        TaskTypes.RestoreOxy,
        TaskTypes.ResetReactor,
        TaskTypes.FixComms,
        TaskTypes.FixLights,
        TaskTypes.ResetSeismic,
        TaskTypes.StopCharles,
        TaskTypes.SubmitScan,
        TaskTypes.UploadData
        
    ];

    public override void OnShipStatusBegin(ShipStatus ship)
    {
        if (!AmongUsClient.Instance.AmHost)
            return;
        
        RpcShuffleConsoles(ship, Environment.TickCount);
    }

    [MethodRpc((uint)AUShuffleRpc.ShuffleConsoles)]
    private static void RpcShuffleConsoles(ShipStatus ship, int seed)
    {
        if (PlayerControl.LocalPlayer.Data.Role.IsImpostor)
            return;
        
        var rand = new Random(seed);
        var consoles = ship.AllConsoles.Where(IsValidTaskConsole).ToList();
        var consoleRooms = consoles.ToDictionary(c => c, c => c.Room);
        var swapped = consoles.Select(c => (c.TaskTypes, c.ValidTasks, c.ConsoleId, c.Room)).ToList();

        // Fisher-Yates shuffle to swap the data of all consoles
        for (int i = swapped.Count - 1; i > 0; i--)
        {
            int j = rand.Next(i + 1);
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

        Coroutines.Start(CoUpdateTasksText(ship, consoleRooms));
    }

    private static IEnumerator CoUpdateTasksText(ShipStatus ship, Dictionary<Console, SystemTypes> consoleRooms)
    {
        yield return new WaitUntil((Func<bool>)(() => PlayerControl.LocalPlayer.myTasks is not null && PlayerControl.LocalPlayer.myTasks.Count > 0));
        var tasks = PlayerControl.LocalPlayer.myTasks;

        foreach (var task in tasks)
        {
            var normTask = task.TryCast<NormalPlayerTask>();
            if (normTask is null || ExceptedTaskTypes.Contains(normTask.TaskType))
                continue;

            var console = consoleRooms.Keys.FirstOrDefault(normTask.ValidConsole);

            if (console is null)
                continue;
            
            normTask.StartAt = consoleRooms[console];
            normTask.LocationDirty = true;
        }
    }
    
    private static bool IsValidTaskConsole(Console console)
        => (console.TaskTypes.Count > 0 || console.ValidTasks.Count > 0) &&
           !console.TaskTypes.Any(ExceptedTaskTypes.Contains) &&
           !console.ValidTasks.Any(vt => ExceptedTaskTypes.Contains(vt.taskType));
}