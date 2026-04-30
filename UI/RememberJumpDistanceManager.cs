using RememberJumpDistance.Configuration;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using Object = UnityEngine.Object;

namespace RememberJumpDistance.UI;

public sealed class RememberJumpDistanceManager : IInitializable, IDisposable
{
    private static readonly FieldInfo PlayerSettingsPanelControllerField =
        typeof(GameplaySetupViewController).GetField("_playerSettingsPanelController", BindingFlags.Instance | BindingFlags.NonPublic);

    private readonly PlayerDataModel _playerDataModel;
    private readonly PluginConfig _config;
    private readonly GameplaySetupViewController _gameplaySetupViewController;

    private StandardLevelDetailView _currentView;
    private JumpDistancePanel _panel;
    private string _currentKey;

    public static RememberJumpDistanceManager Instance { get; private set; }

    public RememberJumpDistanceManager(
        PlayerDataModel playerDataModel,
        PluginConfig config,
        [InjectOptional] GameplaySetupViewController gameplaySetupViewController = null)
    {
        _playerDataModel = playerDataModel;
        _config = config;
        _gameplaySetupViewController = gameplaySetupViewController;
    }

    public void Initialize()
    {
        Instance = this;
    }

    public void Dispose()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void RefreshView(StandardLevelDetailView view)
    {
        if (view == null || !view.beatmapKey.IsValid())
        {
            if (_panel != null)
            {
                _panel.gameObject.SetActive(false);
            }

            return;
        }

        string key = view.beatmapKey.SerializedName();
        float offset = _config.GetOffset(key);
        _currentView = view;
        _currentKey = key;

        EnsurePanel(view);

        ApplyOffset(offset);
        _panel.SetSelectedOffset(offset);
        _panel.gameObject.SetActive(true);
    }

    private void EnsurePanel(StandardLevelDetailView view)
    {
        Button templateButton = view.actionButton;
        Transform parent = ResolvePanelParent(view);
        if (parent == null)
        {
            Plugin.Log?.Warn("Could not find RememberJumpDistance menu parent.");
            return;
        }

        if (_panel != null && _panel.gameObject != null)
        {
            if (_panel.transform.parent != parent)
            {
                _panel.transform.SetParent(parent, false);
                ConfigurePanelHost((RectTransform)_panel.transform);
                _panel.transform.SetAsLastSibling();
                Plugin.Log?.Debug($"Moved RememberJumpDistance panel to {GetTransformPath(parent)}");
            }

            return;
        }

        Transform existing = parent.Find("RememberJumpDistancePanel");

        if (existing != null && existing.TryGetComponent(out JumpDistancePanel existingPanel))
        {
            _panel = existingPanel;
            _panel.transform.SetAsLastSibling();
            return;
        }

        GameObject panelObject = new GameObject("RememberJumpDistancePanel", typeof(RectTransform));
        panelObject.layer = templateButton.gameObject.layer;
        panelObject.transform.SetParent(parent, false);
        ConfigurePanelHost((RectTransform)panelObject.transform);

        _panel = panelObject.AddComponent<JumpDistancePanel>();
        _panel.Construct(templateButton, HandleOffsetSelected);
        Plugin.Log?.Debug($"Created RememberJumpDistance panel under {GetTransformPath(parent)}");
    }

    private Transform ResolvePanelParent(StandardLevelDetailView view)
    {
        LevelCollectionNavigationController navigationController = view.GetComponentInParent<LevelCollectionNavigationController>();
        if (navigationController == null)
        {
            navigationController = Object.FindObjectOfType<LevelCollectionNavigationController>();
        }

        return navigationController != null ? navigationController.transform.parent : null;
    }

    private static void ConfigurePanelHost(RectTransform rectTransform)
    {
        if (rectTransform == null)
        {
            return;
        }

        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        rectTransform.localScale = Vector3.one;
        rectTransform.localRotation = Quaternion.identity;

        LayoutElement layoutElement = rectTransform.GetComponent<LayoutElement>() ?? rectTransform.gameObject.AddComponent<LayoutElement>();
        layoutElement.ignoreLayout = true;
    }

    private static string GetTransformPath(Transform transform)
    {
        if (transform == null)
        {
            return "<null>";
        }

        string path = transform.name;
        Transform current = transform.parent;
        while (current != null)
        {
            path = current.name + "/" + path;
            current = current.parent;
        }

        return path;
    }

    private void HandleOffsetSelected(float offset)
    {
        if (string.IsNullOrEmpty(_currentKey))
        {
            return;
        }

        _config.SetOffset(_currentKey, offset);
        ApplyOffset(offset);
        _panel.SetSelectedOffset(offset);
    }

    private void ApplyOffset(float offset)
    {
        PlayerData playerData = _playerDataModel.playerData;
        PlayerSpecificSettings current = playerData.playerSpecificSettings;

        if (current.noteJumpDurationTypeSettings != NoteJumpDurationTypeSettings.Dynamic ||
            Mathf.Abs(current.noteJumpStartBeatOffset - offset) >= 0.001f)
        {
            PlayerSpecificSettings updated = current.CopyWith(
                noteJumpDurationTypeSettings: NoteJumpDurationTypeSettings.Dynamic,
                noteJumpStartBeatOffset: offset);

            playerData.SetPlayerSpecificSettings(updated);
            _playerDataModel.Save();
        }

        SyncGameplaySetupSettings(playerData);
        Plugin.Log?.Info($"Applied note jump offset: {offset:0.##}");
    }

    public void ApplyConfiguredOffsetForGameplay(BeatmapKey beatmapKey, ref PlayerSpecificSettings playerSpecificSettings)
    {
        if (!beatmapKey.IsValid())
        {
            return;
        }

        float offset = _config.GetOffset(beatmapKey.SerializedName());

        if (playerSpecificSettings.noteJumpDurationTypeSettings == NoteJumpDurationTypeSettings.Dynamic &&
            Mathf.Abs(playerSpecificSettings.noteJumpStartBeatOffset - offset) < 0.001f)
        {
            return;
        }

        playerSpecificSettings = playerSpecificSettings.CopyWith(
            noteJumpDurationTypeSettings: NoteJumpDurationTypeSettings.Dynamic,
            noteJumpStartBeatOffset: offset);

        Plugin.Log?.Info($"Applied configured note jump offset for gameplay: {offset:0.##}");
    }

    private void SyncGameplaySetupSettings(PlayerData playerData)
    {
        PlayerSettingsPanelController playerSettingsPanelController = ResolvePlayerSettingsPanelController();

        if (playerSettingsPanelController == null)
        {
            Plugin.Log?.Warn("Could not find Beat Saber player settings panel controller to synchronize note jump offset.");
            return;
        }

        playerSettingsPanelController.SetData(playerData);
    }

    private PlayerSettingsPanelController ResolvePlayerSettingsPanelController()
    {
        GameplaySetupViewController gameplaySetupViewController = _gameplaySetupViewController;

        if (gameplaySetupViewController == null)
        {
            gameplaySetupViewController = Object.FindObjectOfType<GameplaySetupViewController>();
        }

        if (gameplaySetupViewController != null &&
            PlayerSettingsPanelControllerField?.GetValue(gameplaySetupViewController) is PlayerSettingsPanelController controller)
        {
            return controller;
        }

        return Object.FindObjectOfType<PlayerSettingsPanelController>();
    }
}
