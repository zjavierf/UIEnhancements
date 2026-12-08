#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HMUI;
using JetBrains.Annotations;
using UnityEngine;

namespace UIEnhancements.UI;

[UsedImplicitly]
internal sealed class BackgroundTargetResolver : IDisposable
{
    private readonly Dictionary<ViewController, string> _vcToBackgroundKey = new();
    private readonly Dictionary<string, ViewController.DidActivateDelegate> _keyToActivationHandler = new();
    private readonly HashSet<NavigationController> _observedNavControllers = new();
    private BackgroundController? _controller;
    private ViewController? _modSettingsViewController;
    private bool _isWatchingModSettings;

    internal void AttachController(BackgroundController controller) => _controller = controller;

    internal void EnsureNavigationObservers()
    {
        foreach (var nav in Resources.FindObjectsOfTypeAll<NavigationController>())
        {
            if (nav == null || _observedNavControllers.Contains(nav)) continue;
            _observedNavControllers.Add(nav);
            nav.didActivateEvent += OnAnyNavigationActivated;
        }
    }

    internal void StartWatchingModSettings() => _ = WatchForModSettingsViewControllerAsync();

    internal Transform? FindViewControllerByName(
        string vcNameOrTypeName,
        bool subscribeActivate = false,
        string? backgroundKey = null)
    {
        var vc = Resources.FindObjectsOfTypeAll<ViewController>()
            .FirstOrDefault(v => v.name == vcNameOrTypeName || v.GetType().Name == vcNameOrTypeName);

        if (vc == null)
        {
            if (vcNameOrTypeName == "PlatformLeaderboardViewController")
            {
                Plugin.Log.Warn("[UIEnhancements] PlatformLeaderboardViewController not found yet.");
            }
            return null;
        }

        if (subscribeActivate && backgroundKey != null)
        {
            SubscribeViewControllerActivation(vc, backgroundKey);
        }

        return vc.transform;
    }

    internal Transform? FindViewControllerByTypeFullName(
        string fullName,
        bool subscribeActivate = false,
        string? backgroundKey = null)
    {
        var vc = Resources.FindObjectsOfTypeAll<ViewController>()
            .FirstOrDefault(v => v.GetType().FullName == fullName);

        if (vc == null) return null;

        if (fullName == BackgroundDefinition.ModSettingsViewControllerTypeName)
        {
            AttachModSettingsViewController(vc);
        }
        else if (subscribeActivate && backgroundKey != null)
        {
            SubscribeViewControllerActivation(vc, backgroundKey);
        }

        return vc.transform;
    }

    private Transform? FindViewControllerByName(string vcName, bool subscribeActivate)
    {
        string key = vcName switch
        {
            "PlatformLeaderboardViewController" => "Leaderboard",
            "MenuButtonsViewController" => "Mods",
            "PlayerOptionsViewController" => "PlayerOptions",
            "SettingsNavigationController" => "Settings",
            "OptionsViewController" => "Options",
            _ => vcName
        };

        return FindViewControllerByName(vcName, subscribeActivate, key);
    }

    private Transform? FindViewControllerByTypeFullName(string fullName, bool subscribeActivate)
    {
        string key = fullName switch
        {
            BackgroundDefinition.ModSettingsViewControllerTypeName => "ModSettings",
            _ => fullName
        };

        return FindViewControllerByTypeFullName(fullName, subscribeActivate, key);
    }

    private void OnAnyNavigationActivated(bool firstActivation, bool addedToHierarchy, bool screenSystemIsEnabled)
    {
        EnsureNavigationObservers();
        StartWatchingModSettings();
    }

    private async Task WatchForModSettingsViewControllerAsync()
    {
        if (_isWatchingModSettings) return;
        _isWatchingModSettings = true;

        try
        {
            for (int i = 0; i < 120; i++)
            {
                var vc = Resources.FindObjectsOfTypeAll<ViewController>()
                    .FirstOrDefault(v => v != null && v.GetType().FullName == BackgroundDefinition.ModSettingsViewControllerTypeName);

                if (vc != null)
                {
                    AttachModSettingsViewController(vc);

                    if (vc.isActiveAndEnabled && _controller?.Get("ModSettings") is { } inst)
                    {
                        await Task.Yield();
                        await inst.BuildOrReloadBsml(force: true);
                        return;
                    }
                }

                await Task.Delay(50);
            }
        }
        finally
        {
            _isWatchingModSettings = false;
        }
    }

    private void AttachModSettingsViewController(ViewController vc)
    {
        if (_modSettingsViewController == vc) return;

        if (_modSettingsViewController != null)
        {
            _modSettingsViewController.didActivateEvent -= OnModSettingsViewControllerActivated;
        }

        _modSettingsViewController = vc;
        _modSettingsViewController.didActivateEvent += OnModSettingsViewControllerActivated;
    }

    private void OnModSettingsViewControllerActivated(bool firstActivation, bool addedToHierarchy, bool screenSystemIsEnabled)
    {
        Plugin.Log.Info(
            $"[UIEnhancements] SettingsMenuListViewController activated (first={firstActivation}, added={addedToHierarchy}, screenEnabled={screenSystemIsEnabled}, active={_modSettingsViewController?.isActiveAndEnabled})");

        if (_controller?.Get("ModSettings") is { } inst)
        {
            _ = ForceBuildModSettingsNextFrameAsync(inst);
        }
    }

    private static async Task ForceBuildModSettingsNextFrameAsync(BackgroundInstance inst)
    {
        await Task.Yield();
        await Task.Yield();
        await inst.BuildOrReloadBsml(force: true);
    }

    private void SubscribeViewControllerActivation(ViewController vc, string backgroundKey)
    {
        if (_vcToBackgroundKey.TryGetValue(vc, out var existingKey) && existingKey == backgroundKey)
        {
            return;
        }

        if (!_keyToActivationHandler.TryGetValue(backgroundKey, out var handler))
        {
            handler = (firstActivation, addedToHierarchy, screenSystemIsEnabled) =>
            {
                if (_controller?.Get(backgroundKey) is not { } inst) return;

                if (!inst.HasContainer || inst.Definition.ReloadOnViewActivate)
                {
                    _ = inst.BuildOrReloadBsml();
                }
                else if (inst.Definition.ResetOnViewActivate)
                {
                    _ = inst.EnsureParentAndResetNextFrameAsync();
                }
            };
            _keyToActivationHandler[backgroundKey] = handler;
        }

        vc.didActivateEvent -= handler;
        vc.didActivateEvent += handler;
        _vcToBackgroundKey[vc] = backgroundKey;
    }

    public void Dispose()
    {
        if (_modSettingsViewController != null)
        {
            _modSettingsViewController.didActivateEvent -= OnModSettingsViewControllerActivated;
            _modSettingsViewController = null;
        }

        foreach (var nav in _observedNavControllers)
        {
            if (nav != null)
            {
                nav.didActivateEvent -= OnAnyNavigationActivated;
            }
        }
        _observedNavControllers.Clear();

        foreach (var kvp in _vcToBackgroundKey)
        {
            if (kvp.Key != null && _keyToActivationHandler.TryGetValue(kvp.Value, out var handler))
            {
                kvp.Key.didActivateEvent -= handler;
            }
        }
        _vcToBackgroundKey.Clear();
        _keyToActivationHandler.Clear();
    }
}