using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Reactor;
using Reactor.Utilities;

namespace AUShuffle;

[BepInAutoPlugin("dev.palmforest.aushuffle", "AUShuffle", "1.0")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
public partial class AUShufflePlugin : BasePlugin
{
    public Harmony Harmony { get; } = new(Id);

    public static new BepInEx.Logging.ManualLogSource Log { get; private set; } = null!;

    public override void Load()
    {
        ReactorCredits.Register<AUShufflePlugin>(ReactorCredits.AlwaysShow);
        Harmony.PatchAll();

        Log = base.Log;
    }

    public override bool Unload()
    {
        Harmony.UnpatchSelf();
        return base.Unload();
    }
}
