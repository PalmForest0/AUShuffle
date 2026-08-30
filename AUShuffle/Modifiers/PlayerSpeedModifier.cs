using System;
using AUShuffle.Core;
using Reactor.Networking.Attributes;

namespace AUShuffle.Modifiers;

internal sealed class PlayerSpeedModifier : BaseModifier
{
    private const float MinSpeed = 0.75f;
    private const float MaxSpeed = 3.75f;
    
    public override string Name { get; } = "Speed Shuffle";
    public override string Description { get; } = "Randomises every player's speed within a certain range.";

    public override void OnShipStatusBegin(ShipStatus ship)
    {
        if (!AmongUsClient.Instance.AmHost)
            return;
        
        var rand = new Random(Environment.TickCount);
        
        foreach(var player in PlayerControl.AllPlayerControls)
            RpcSetPlayerSpeed(player, (float)(MinSpeed + rand.NextDouble() * (MaxSpeed - MinSpeed)));
    }
    
    [MethodRpc((uint)AUShuffleRpc.SetPlayerSpeed)]
    private static void RpcSetPlayerSpeed(PlayerControl player, float speed)
    {
        player.MyPhysics.Speed = speed;
    }
}