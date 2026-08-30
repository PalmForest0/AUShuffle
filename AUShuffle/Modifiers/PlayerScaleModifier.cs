using System;
using AUShuffle.Core;
using Reactor.Networking.Attributes;
using UnityEngine;

namespace AUShuffle.Modifiers;

internal sealed class PlayerScaleModifier : BaseModifier
{
    private const float MinScale = 0.5f;
    private const float MaxScale = 1.5f;

    public override string Name { get; } = "Random Size";
    public override string Description { get; } = "Randomises every player's size.";

    public override void OnShipStatusBegin(ShipStatus ship)
    {
        if (!AmongUsClient.Instance.AmHost)
            return;

        var rand = new System.Random(Environment.TickCount);

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            float scale = (float)(MinScale + rand.NextDouble() * (MaxScale - MinScale));
            RpcSetPlayerScale(player, scale);
        }
    }

    [MethodRpc((uint)AUShuffleRpc.SetPlayerScale)]
    private static void RpcSetPlayerScale(PlayerControl player, float scale)
    {
        player.transform.localScale = Vector3.one * scale;
    }
}