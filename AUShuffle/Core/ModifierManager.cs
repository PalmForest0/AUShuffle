using System;
using System.Collections;
using AUShuffle.Modifiers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using UnityEngine;

namespace AUShuffle.Core;

internal sealed class ModifierManager
{
    [MemberNotNullWhen(true, nameof(Instance))]
    public static bool Active => Instance is not null;
    public static ModifierManager? Instance { get; private set; }

    public int ActiveModifierCount { get; private set; } = 3;
    public List<BaseModifier> ActiveModifiers { get; } = [];
    public List<BaseModifier> Modifiers { get; } =
    [
        new TaskShuffleModifier(),
        new PlayerSpeedModifier(),
        new PlayerColorModifier(),
    ];

    private ModifierManager() { }
    
    public static void Initialise(ShipStatus ship)
    {
        Instance = new ModifierManager();
        AUShufflePlugin.Log.LogMessage("ModifierManager initialised during ShipStatus.Begin.");
    }
    
    [MethodRpc((byte)AUShuffleRpc.SelectModifiers)]
    public static void RpcSelectModifiers(ShipStatus ship, int seed, int count)
    {
        Coroutines.Start(CoSelectModifiers(seed, count));
    }
    
    private static IEnumerator CoSelectModifiers(int seed, int count)
    {
        yield return new WaitUntil((Func<bool>)(() => Active));

        var target = Instance!;
        AUShufflePlugin.Log.LogMessage($"[ModifierManager] Coroutine populating instance {target.GetHashCode()}");

        var rand = new System.Random(seed);
        target.ActiveModifiers.AddRange(target.Modifiers.OrderBy(x => rand.Next()).Take(count));

        AUShufflePlugin.Log.LogMessage(
            $"[ModifierManager] Populated instance {target.GetHashCode()} with {target.ActiveModifiers.Count} entries. " +
            $"Current live Instance is {Instance?.GetHashCode()}");
    }

    public string UpdateTaskPanelText(string originalText)
    {
        var modifiers = ActiveModifiers.Select(m => m.Name).ToList();

        string firstLine = string.Join(", ", modifiers.Take(2));
        string remainingLines = string.Join("\n",
            modifiers.Skip(2)
                .Chunk(3)
                .Select(chunk => string.Join(", ", chunk))
        );

        string modifierText = string.IsNullOrEmpty(remainingLines)
            ? firstLine
            : $"{firstLine}\n{remainingLines}";

        return $"<color=#00DD00FF>Active Modifiers: {modifierText}</color>\n{originalText}";
    }
}
