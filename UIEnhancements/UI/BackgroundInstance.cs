#pragma warning disable CS0649
#nullable enable
#if DEBUG
using System.IO;
#endif
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.Attributes;
using UIEnhancements.Configuration;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace UIEnhancements.UI;

internal sealed class BackgroundInstance
{
#if DEBUG
    private const string BsmlDevRoot =
        @"C:\Users\Admin\Downloads\BSM\# Projects\UIEnhancements\UIEnhancements\UI\BSML";
#endif

    private readonly BackgroundController _controller;
    private readonly BackgroundDefinition _def;
    private readonly PanelStyleConfig _style;
    private readonly List<Graphic> _borderGraphics = new();
    private readonly List<Graphic> _panelGraphics = new();
    private GameObject? _container;
    private bool _isBuilding;

    [UIComponent("OuterPanel")]
    internal readonly HorizontalLayoutGroup? OuterPanel = null!;

    [UIComponent("InnerPanel")]
    internal readonly HorizontalLayoutGroup? InnerPanel = null!;

    [UIValue("bg-alpha")]
    private float BgAlpha => _style.EffectiveBgAlpha;

    [UIValue("bg-color")]
    private string BgColor => "#" + ColorUtility.ToHtmlStringRGB(_style.EffectiveBgColor);

    [UIValue("border-alpha")]
    private float BorderAlpha => _style.EffectiveBorderAlpha;

    [UIValue("border-color")]
    private string BorderColor => "#" + ColorUtility.ToHtmlStringRGB(_style.EffectiveBorderColor);

    internal bool HasContainer => _container != null;

    internal BackgroundDefinition Definition => _def;

    internal BackgroundInstance(BackgroundController controller, BackgroundDefinition def)
    {
        _controller = controller;
        _def = def;
        _style = PluginConfig.Instance.GetStyle(def.Key);
    }

    internal void ApplyStyleLiveOrRebuild()
    {
        if (!PluginConfig.Instance.IsEnabled(_def.Key))
        {
            DestroyContainer();
            return;
        }

        if (_container == null || _borderGraphics.Count == 0 || _panelGraphics.Count == 0)
        {
            _ = BuildOrReloadBsml();
            return;
        }

        Color borderColor = _style.EffectiveBorderColor;
        borderColor.a = _style.EffectiveBorderAlpha;
        foreach (var graphic in _borderGraphics)
        {
            if (graphic != null)
            {
                graphic.color = borderColor;
            }
        }

        Color bgColor = _style.EffectiveBgColor;
        bgColor.a = _style.EffectiveBgAlpha;
        foreach (var graphic in _panelGraphics)
        {
            if (graphic != null)
            {
                graphic.color = bgColor;
            }
        }
    }

    internal void DestroyContainer()
    {
        _borderGraphics.Clear();
        _panelGraphics.Clear();

        if (_container != null)
        {
            Object.Destroy(_container);
            _container = null;
        }
    }

    internal async Task EnsureParentAndResetNextFrameAsync()
    {
        if (_container == null) return;

        EnsureParentAndResetTransform();

        for (int i = 0; i < 4; i++)
        {
            await Task.Yield();
            if (_container == null) return;
        }

        EnsureParentAndResetTransform();
    }

    internal void EnsureParentAndResetTransform()
    {
        if (_container == null) return;

        Transform? resolvedParent = _def.ParentResolver(_controller);
        if (resolvedParent != null && _container.transform.parent != resolvedParent)
        {
            _container.transform.SetParent(resolvedParent, false);
        }

        ResetTransform();
    }

    internal async Task BuildOrReloadBsml(bool force = false)
    {
        if (_isBuilding && !force) return;
        _isBuilding = true;

        try
        {
            if (_container != null)
            {
                DestroyContainer();
                while (_container != null)
                {
                    await Task.Yield();
                }
            }

            if (!PluginConfig.Instance.IsEnabled(_def.Key))
            {
                return;
            }

            Transform? parentTransform = _def.ParentResolver(_controller);
            if (_def.RetryUntilFound)
            {
                int retries = 0;
                while (parentTransform == null)
                {
                    if (retries++ > 50) return;
                    await Task.Delay(100);
                    parentTransform = _def.ParentResolver(_controller);
                }
            }

            if (parentTransform == null)
            {
                if (_def.Key == "SongList")
                {
                    Plugin.Log?.Error("LevelCollectionViewController or its transform was null.");
                }
                else if (_def.Key == "Mods")
                {
                    Plugin.Log.Warn("[UIEnhancements] MenuButtonsViewController not found yet.");
                }
                return;
            }

            _container = new GameObject($"{_def.Key}BackgroundContainer");
            _container.transform.SetParent(parentTransform, false);
            ResetTransform();

            string bsmlContent = LoadBsmlContent();
            BSMLParser.Instance.Parse(bsmlContent, _container, this);
            CacheStyleGraphics();

            if (_def.FullResetTransform)
            {
                ResetTransform();
            }

            if (_def.Key == "MainMenu")
            {
                _controller.AdaptiveSizer.ApplyMainMenuAdaptiveSize();
                #if DEBUG
                Plugin.Log.Info("[UIEnhancements] Successfully parsed/hot-reloaded MainMenuBackground layout.");
                #endif
            }
            else
            {
                #if DEBUG
                Plugin.Log.Info($"[UIEnhancements] Successfully built {_def.Key}Background.");
                #endif
            }
        }
        finally
        {
            _isBuilding = false;
        }
    }

    private void CacheStyleGraphics()
    {
        _borderGraphics.Clear();
        _panelGraphics.Clear();

        if (_container == null) return;

        foreach (var layout in _container.GetComponentsInChildren<HorizontalLayoutGroup>(true))
        {
            var graphic = layout.GetComponent<Graphic>();
            if (graphic == null) continue;

            if (layout.name.EndsWith("BackgroundPanel", System.StringComparison.Ordinal)
                || layout.name == "InnerPanel")
            {
                _panelGraphics.Add(graphic);
            }
            else
            {
                _borderGraphics.Add(graphic);
            }
        }
    }

    private string LoadBsmlContent()
    {
#if DEBUG
        string devPath = Path.Combine(BsmlDevRoot, _def.BsmlFileName);
        if (File.Exists(devPath))
        {
            return File.ReadAllText(devPath);
        }
#endif
        return Utilities.GetResourceContent(Assembly.GetExecutingAssembly(), _def.BsmlResourceName);
    }

    internal void ResetTransform()
    {
        if (_container == null) return;

        RectTransform rect = _container.GetComponent<RectTransform>()
            ?? _container.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition3D = _def.LocalPosition;
        rect.localPosition = _def.LocalPosition;
        rect.localRotation = Quaternion.identity;
        rect.localScale = Vector3.one;

        _container.transform.SetAsFirstSibling();

        if (_def.FullResetTransform)
        {
            Canvas.ForceUpdateCanvases();
            foreach (var childRect in _container.GetComponentsInChildren<RectTransform>(true))
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(childRect);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
            Canvas.ForceUpdateCanvases();
        }
    }
}