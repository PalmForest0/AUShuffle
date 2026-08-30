using System;
using System.Linq;

namespace AUShuffle.Modifiers;

internal sealed class PlayerColorModifier : BaseModifier
{
    public override string Name { get; } = "Colour Shuffle";
    public override string Description { get; } = "Randomises every player's cosmetic colour";

    public override void OnShipStatusBegin(ShipStatus ship)
    {
        if (!AmongUsClient.Instance.AmHost)
            return;
        
        var rand = new Random(Environment.TickCount);
        
        // Get all colour ints and shuffle them
        var colors = Enumerable.Range(0, Palette.PlayerColors.Length).ToList();
        for (int i = colors.Count - 1; i > 0; i--)
        {
            int j = rand.Next(i + 1);
            (colors[i], colors[j]) = (colors[j], colors[i]);
        }

        // Assign each player a random colour
        for (int i = 0; i < PlayerControl.AllPlayerControls.Count; i++)
            PlayerControl.AllPlayerControls[i].RpcSetColor((byte)colors[i]);
    }
}