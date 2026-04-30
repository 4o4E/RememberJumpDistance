using HarmonyLib;
using IPA;
using IPA.Config;
using IPA.Config.Stores;
using IPA.Logging;
using RememberJumpDistance.Configuration;
using RememberJumpDistance.Installers;
using SiraUtil.Zenject;
using System.Reflection;

namespace RememberJumpDistance;

[Plugin(RuntimeOptions.DynamicInit)]
public sealed class Plugin
{
    private const string HarmonyId = "com.404e.rememberjumpdistance";

    private readonly Harmony _harmony;

    internal static Logger Log { get; private set; }

    internal static PluginConfig Config { get; private set; }

    [Init]
    public Plugin(Logger logger, [Config.Name("RememberJumpDistance")] Config config, Zenjector zenjector)
    {
        Log = logger;
        Config = config.Generated<PluginConfig>();
        _harmony = new Harmony(HarmonyId);

        zenjector.UseLogger(logger);
        zenjector.Install<RememberJumpDistanceMenuInstaller>(Location.Menu, Config);
    }

    [OnEnable]
    public void OnEnable()
    {
        _harmony.PatchAll(Assembly.GetExecutingAssembly());
    }

    [OnDisable]
    public void OnDisable()
    {
        _harmony.UnpatchSelf();
    }
}
