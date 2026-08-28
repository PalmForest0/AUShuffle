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

    private readonly Dictionary<TaskTypes, Minigame> _minigamesByType = new ();
    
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
        var allTasks = ship.CommonTasks.Concat(ship.ShortTasks).Concat(ship.LongTasks);
    
        foreach (var task in allTasks)
            _minigamesByType.TryAdd(task.TaskType, task.MinigamePrefab);
    
        var minigames = _minigamesByType.Values.ToList();
    
        foreach (var type in _minigamesByType.Keys.ToList())
            _minigamesByType[type] = minigames[ModifierManager.Random.Next(minigames.Count)];
        
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            foreach (var task in player.myTasks)
            {
                var normTask = task.TryCast<NormalPlayerTask>();
                
                if (normTask is null || ExceptedTaskTypes.Contains(task.TaskType))
                    continue;

                var minigame = _minigamesByType.GetValueOrDefault(task.TaskType);
                
                if(minigame && minigame is not null)
                {
                    normTask.MinigamePrefab = minigame;
                }
            }
        }
    }
}