using System;
using System.Collections;
using AUShuffle.Modifiers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using UnityEngine;
using Random = System.Random;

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
        
        if (AmongUsClient.Instance.AmHost)
            RpcSelectModifiers(ship, Environment.TickCount, Instance.ActiveModifierCount);
    }
    
    [MethodRpc((uint)AUShuffleRpc.SelectModifiers)]
    private static void RpcSelectModifiers(ShipStatus ship, int seed, int count)
    {
        Coroutines.Start(CoSelectModifiers(seed, count));
    }
    
    private static IEnumerator CoSelectModifiers(int seed, int count)
    {
        yield return new WaitUntil((Func<bool>)(() => Active));
        
        var rand = new Random(seed);
        Instance!.ActiveModifiers.AddRange(Instance.Modifiers.OrderBy(x => rand.Next()).Take(count));
    }
}
