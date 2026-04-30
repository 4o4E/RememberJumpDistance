using RememberJumpDistance.Configuration;
using RememberJumpDistance.UI;
using Zenject;

namespace RememberJumpDistance.Installers;

public sealed class RememberJumpDistanceMenuInstaller : Installer
{
    private readonly PluginConfig _config;

    public RememberJumpDistanceMenuInstaller(PluginConfig config)
    {
        _config = config;
    }

    public override void InstallBindings()
    {
        Container.BindInstance(_config).AsSingle();
        Container.BindInterfacesTo<SettingsMenuManager>().AsSingle();
        Container.BindInterfacesAndSelfTo<RememberJumpDistanceManager>().AsSingle().NonLazy();
    }
}
