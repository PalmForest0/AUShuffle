using AUShuffle.Modifiers;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace AUShuffle.Core;

internal sealed class ModifierManager
{
    [MemberNotNullWhen(true, nameof(Instance))]
    public static bool Active => Instance is not null;
    public static ModifierManager? Instance { get; private set; }
    public static Random Random { get; } = new();

    public List<BaseModifier> ActiveModifiers { get; } = [];
    public List<BaseModifier> Modifiers { get; } =
    [
        new TaskShuffleModifier()
    ];

    public static void Initialise()
    {
        Instance = new ModifierManager();   
    }

    private ModifierManager()
    {
        
    }
}
