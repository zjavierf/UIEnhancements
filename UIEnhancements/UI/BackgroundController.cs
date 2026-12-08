#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HMUI;
using JetBrains.Annotations;
using SiraUtil.Zenject;
using Zenject;

namespace UIEnhancements.UI;

[UsedImplicitly]
internal sealed class BackgroundController : IAsyncInitializable, IDisposable
{
    internal static BackgroundController? Instance { get; private set; }

    [Inject] internal readonly MainMenuViewController MainMenuViewController = null!;
    [Inject] internal readonly LevelCollectionViewController LevelCollectionViewController = null!;
    [Inject] internal readonly GameplaySetupViewController GameplaySetupViewController = null!;
    [Inject] internal readonly LevelSelectionNavigationController LevelSelectionNavigationController = null!;
    [Inject] internal readonly BackgroundTargetResolver TargetResolver = null!;
    [Inject] internal readonly MainMenuAdaptiveSizer AdaptiveSizer = null!;

    private readonly Dictionary<string, BackgroundInstance> _instances = new();
    private readonly List<(ViewController Controller, string BackgroundKey, ViewController.DidActivateDelegate Handler)>
        _resetSubscriptions = new();

    public BackgroundController() => Instance = this;

    internal BackgroundInstance? Get(string key) => _instances.TryGetValue(key, out var inst) ? inst : null;

    internal IEnumerable<BackgroundInstance> All => _instances.Values;

    public async Task InitializeAsync(CancellationToken token)
    {
        TargetResolver.AttachController(this);
        AdaptiveSizer.AttachController(this);

        MainMenuViewController.didActivateEvent += OnMainMenuActivated;
        SubscribeResetOnActivate(LevelCollectionViewController, "SongList");
        SubscribeResetOnActivate(GameplaySetupViewController, "GameplaySettings");
        SubscribeResetOnActivate(LevelSelectionNavigationController, "LevelSelection");

        foreach (var def in BackgroundDefinition.Definitions)
        {
            var instance = new BackgroundInstance(this, def);
            _instances[def.Key] = instance;
            await instance.BuildOrReloadBsml();
        }

        TargetResolver.EnsureNavigationObservers();
        TargetResolver.StartWatchingModSettings();
    }

    public void Dispose()
    {
        MainMenuViewController.didActivateEvent -= OnMainMenuActivated;

        foreach (var (controller, _, handler) in _resetSubscriptions)
        {
            if (controller != null)
            {
                controller.didActivateEvent -= handler;
            }
        }
        _resetSubscriptions.Clear();

        TargetResolver.Dispose();

        foreach (var instance in _instances.Values)
        {
            instance.DestroyContainer();
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void SubscribeResetOnActivate(ViewController controller, string backgroundKey)
    {
        if (controller == null) return;

        ViewController.DidActivateDelegate handler = (_, _, _) =>
        {
            if (Get(backgroundKey) is { HasContainer: true, Definition.ResetOnViewActivate: true } bg)
            {
                _ = bg.EnsureParentAndResetNextFrameAsync();
            }
        };

        controller.didActivateEvent += handler;
        _resetSubscriptions.Add((controller, backgroundKey, handler));
    }

    private void OnMainMenuActivated(bool firstActivation, bool addedToHierarchy, bool screenSystemIsEnabled)
    {
        TargetResolver.EnsureNavigationObservers();
        TargetResolver.StartWatchingModSettings();

        if (!firstActivation && Get("MainMenu")?.HasContainer == true)
        {
            Get("MainMenu")!.ResetTransform();
            AdaptiveSizer.ApplyMainMenuAdaptiveSize();
        }

        if (addedToHierarchy || screenSystemIsEnabled)
        {
            foreach (var def in BackgroundDefinition.Definitions.Where(d => d.ReloadOnViewActivate))
            {
                if (_instances.TryGetValue(def.Key, out var inst))
                {
                    _ = inst.BuildOrReloadBsml();
                }
            }
        }
    }
}