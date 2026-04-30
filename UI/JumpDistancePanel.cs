using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Parser;
using BeatSaberMarkupLanguage.Util;
using System;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RememberJumpDistance.UI;

public sealed class JumpDistancePanel : MonoBehaviour
{
    private const string ResourcePath = "RememberJumpDistance.UI.JumpDistancePanel.bsml";

    private static readonly float[] Offsets = { -0.5f, -0.25f, 0.0f, 0.25f, 0.5f };
    private static readonly string[] Labels = { "近", "较近", "默认", "较远", "远" };
    private static readonly Color NormalTextColor = new Color(0.72f, 0.92f, 1.0f, 1.0f);
    private static readonly Color SelectedTextColor = new Color(1.0f, 0.95f, 0.42f, 1.0f);

    [UIComponent("root")]
    private RectTransform _root = null;

    [UIComponent("nearButton")]
    private Button _nearButton = null;

    [UIComponent("nearerButton")]
    private Button _nearerButton = null;

    [UIComponent("defaultButton")]
    private Button _defaultButton = null;

    [UIComponent("fartherButton")]
    private Button _fartherButton = null;

    [UIComponent("farButton")]
    private Button _farButton = null;

    private readonly Button[] _buttons = new Button[Offsets.Length];
    private readonly TextMeshProUGUI[] _texts = new TextMeshProUGUI[Offsets.Length];

    private Action<float> _selectAction;
    private float _selectedOffset = 0.0f;

    public void Construct(Button templateButton, Action<float> selectAction)
    {
        _selectAction = selectAction;
        ParseView();
        CacheControls();
        SetSelectedOffset(0.0f);
    }

    public void SetSelectedOffset(float offset)
    {
        _selectedOffset = offset;

        for (int i = 0; i < _buttons.Length; i++)
        {
            if (_buttons[i] == null || _texts[i] == null)
            {
                continue;
            }

            bool selected = Mathf.Abs(Offsets[i] - _selectedOffset) < 0.001f;
            _buttons[i].interactable = true;
            _texts[i].text = Labels[i];
            _texts[i].fontSize = selected ? 2.5f : 2.3f;
            _texts[i].color = selected ? SelectedTextColor : NormalTextColor;
        }
    }

    [UIAction("SelectNear")]
    private void SelectNear()
    {
        SelectOffset(0);
    }

    [UIAction("SelectNearer")]
    private void SelectNearer()
    {
        SelectOffset(1);
    }

    [UIAction("SelectDefault")]
    private void SelectDefault()
    {
        SelectOffset(2);
    }

    [UIAction("SelectFarther")]
    private void SelectFarther()
    {
        SelectOffset(3);
    }

    [UIAction("SelectFar")]
    private void SelectFar()
    {
        SelectOffset(4);
    }

    private void SelectOffset(int index)
    {
        Plugin.Log?.Info($"Quick jump distance selected: {Labels[index]} ({Offsets[index]:0.##})");
        _selectAction?.Invoke(Offsets[index]);
    }

    private void ParseView()
    {
        try
        {
            string bsml = Utilities.GetResourceContent(Assembly.GetExecutingAssembly(), ResourcePath);
            ZenjectSingleton<BSMLParser>.Instance.Parse(bsml, gameObject, this);
        }
        catch (Exception ex)
        {
            Plugin.Log?.Error($"Failed to parse RememberJumpDistance BSML view: {ex}");
        }
    }

    private void CacheControls()
    {
        _buttons[0] = _nearButton;
        _buttons[1] = _nearerButton;
        _buttons[2] = _defaultButton;
        _buttons[3] = _fartherButton;
        _buttons[4] = _farButton;

        if (_root != null)
        {
            _root.anchorMin = new Vector2(1.0f, 0.5f);
            _root.anchorMax = new Vector2(1.0f, 0.5f);
            _root.pivot = new Vector2(1.0f, 0.5f);
            _root.anchoredPosition = new Vector2(-7.0f, -39.0f);
            _root.localRotation = Quaternion.identity;
            _root.localScale = Vector3.one;
        }

        for (int i = 0; i < _buttons.Length; i++)
        {
            Button button = _buttons[i];
            if (button == null)
            {
                Plugin.Log?.Warn($"RememberJumpDistance BSML button {i} was not created.");
                continue;
            }

            button.name = $"RememberJumpDistance-{Labels[i]}";
            button.interactable = true;

            LayoutElement layoutElement = button.GetComponent<LayoutElement>() ?? button.gameObject.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 10.5f;
            layoutElement.preferredHeight = 7.0f;
            layoutElement.minWidth = 10.5f;
            layoutElement.minHeight = 7.0f;
            layoutElement.flexibleWidth = 0.0f;
            layoutElement.flexibleHeight = 0.0f;

            TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>(true);
            if (text == null)
            {
                continue;
            }

            text.enableAutoSizing = false;
            text.fontSize = 2.3f;
            text.alignment = TextAlignmentOptions.Center;
            text.color = NormalTextColor;
            text.enableWordWrapping = false;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.raycastTarget = false;

            _texts[i] = text;
        }
    }
}
