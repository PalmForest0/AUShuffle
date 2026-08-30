using UnityEngine;

namespace AUShuffle.Modifiers;

internal abstract class BaseModifier
{
    public abstract string Name { get; }
    public abstract string Description { get; }

    public virtual void OnShipStatusBegin(ShipStatus ship) { }
}
