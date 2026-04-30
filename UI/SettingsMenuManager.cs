using BeatSaberMarkupLanguage.Settings;
using System;
using Zenject;

namespace RememberJumpDistance.UI;

public sealed class SettingsMenuManager : IInitializable, IDisposable
{
    private const string SettingsMenuName = "RememberJumpDistance";
    private const string SettingsResource = "RememberJumpDistance.UI.SettingsView.bsml";

    private readonly BSMLSettings _bsmlSettings;

    public SettingsMenuManager(BSMLSettings bsmlSettings)
    {
        _bsmlSettings = bsmlSettings;
    }

    public void Initialize()
    {
        _bsmlSettings.AddSettingsMenu(SettingsMenuName, SettingsResource, this);
    }

    public void Dispose()
    {
        _bsmlSettings.RemoveSettingsMenu(this);
    }
}
