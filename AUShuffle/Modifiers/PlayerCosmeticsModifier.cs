using System;
using System.Collections;
using Reactor.Utilities;

namespace AUShuffle.Modifiers;

internal sealed class PlayerCosmeticsModifier : BaseModifier
{
    public override string Name { get; } = "Random Cosmetics";
    public override string Description { get; } = "Gives every player a random set of cosmetics.";

    public override void OnShipStatusBegin(ShipStatus ship)
    {
        if (!AmongUsClient.Instance.AmHost)
            return;

        Coroutines.Start(CoSetRandomCosmetics());
    }

    private static IEnumerator CoSetRandomCosmetics()
    {
        var rand = new Random(Environment.TickCount);

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            player.RpcSetHat(HatManager.Instance.allHats[rand.Next(HatManager.Instance.allHats.Length)].ProductId);
            yield return null;

            player.RpcSetSkin(HatManager.Instance.allSkins[rand.Next(HatManager.Instance.allSkins.Length)].ProductId);
            yield return null;

            player.RpcSetVisor(HatManager.Instance.allVisors[rand.Next(HatManager.Instance.allVisors.Length)].ProductId);
            yield return null;

            player.RpcSetNamePlate(HatManager.Instance.allNamePlates[rand.Next(HatManager.Instance.allNamePlates.Length)].ProductId);
            yield return null;

            player.RpcSetPet(HatManager.Instance.allPets[rand.Next(HatManager.Instance.allPets.Length)].ProductId);
            yield return null;
        }
    }
}