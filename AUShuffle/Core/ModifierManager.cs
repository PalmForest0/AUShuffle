using AUShuffle.Modifiers;
using System.Collections.Generic;

namespace AUShuffle.Core;

internal class ModifierManager
{
    public static readonly List<BaseModifier> AllModifiers =
    [
        new TaskShuffleModifier()
    ];

    public static readonly List<BaseModifier> ActiveModifiers = [];
}
