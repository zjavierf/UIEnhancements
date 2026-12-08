#nullable enable
using System;
using System.Collections.Generic;
using HarmonyLib;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UIEnhancements.UI;

[UsedImplicitly]
internal sealed class MainMenuAdaptiveSizer
{
    private static readonly string[] MainMenuButtonFields =
    {
        "_soloButton",
        "_partyButton",
        "_campaignButton",
        "_multiplayerButton",
        "_beatmapEditorButton"
    };

    [Inject] private readonly MainMenuViewController _mainMenuViewController = null!;
    private BackgroundController? _controller;
    private Button[]? _cachedMainMenuButtons;

    internal void AttachController(BackgroundController controller) => _controller = controller;

    internal void ApplyMainMenuAdaptiveSize()
    {
        try
        {
            var mainMenu = _controller?.Get("MainMenu");
            if (mainMenu?.OuterPanel == null || mainMenu.InnerPanel == null || _mainMenuViewController == null) return;

            int visibleButtons = CountVisibleMainMenuButtons();

            (float outerWidth, float innerWidth) = visibleButtons switch
            {
                <= 1 => (53f, 50f),
                2 => (68f, 65f),
                3 => (103f, 100f),
                _ => (133f, 130f)
            };

            var outerLayout = mainMenu.OuterPanel.GetComponent<LayoutElement>()
                ?? mainMenu.OuterPanel.gameObject.AddComponent<LayoutElement>();
            outerLayout.preferredWidth = outerWidth;

            var innerLayout = mainMenu.InnerPanel.GetComponent<LayoutElement>()
                ?? mainMenu.InnerPanel.gameObject.AddComponent<LayoutElement>();
            innerLayout.preferredWidth = innerWidth;

            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)mainMenu.InnerPanel.transform);
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)mainMenu.OuterPanel.transform);
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[UIEnhancements] Failed to apply adaptive size: {ex}");
        }
    }

    private int CountVisibleMainMenuButtons()
    {
        if (_cachedMainMenuButtons == null)
        {
            var list = new List<Button>(MainMenuButtonFields.Length);
            foreach (string fieldName in MainMenuButtonFields)
            {
                var btn = Traverse.Create(_mainMenuViewController).Field(fieldName)?.GetValue<Button>();
                if (btn != null)
                {
                    list.Add(btn);
                }
            }
            _cachedMainMenuButtons = list.ToArray();
        }

        int count = 0;
        foreach (var btn in _cachedMainMenuButtons)
        {
            if (btn.gameObject.activeInHierarchy)
            {
                count++;
            }
        }

        return count;
    }
}