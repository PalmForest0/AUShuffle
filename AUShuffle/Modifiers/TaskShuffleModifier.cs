using UnityEngine;

namespace AUShuffle.Modifiers;

internal class TaskShuffleModifier : BaseModifier
{
    public override string Name { get; } = "Task Shuffle";
    public override string Description { get; } = "Shuffles the console locations of most tasks on the map.";
    public override Color Color { get; } = Color.green;

    public override void OnShipStatusBegin(ShipStatus ship)
    {
        
    }
}
