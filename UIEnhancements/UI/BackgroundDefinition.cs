#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UIEnhancements.UI;

internal sealed class BackgroundDefinition
{
    internal const string ModSettingsViewControllerTypeName =
        "BeatSaberMarkupLanguage.Settings.UI.ViewControllers.SettingsMenuListViewController";

    public string Key { get; }
    public string BsmlResourceName { get; }
    public string BsmlFileName { get; }
    public Vector3 LocalPosition { get; }
    public bool FullResetTransform { get; }
    public bool RetryUntilFound { get; }
    public bool ReloadOnViewActivate { get; }
    public bool ResetOnViewActivate { get; }
    public Func<BackgroundController, Transform?> ParentResolver { get; }

    public BackgroundDefinition(
        string key,
        string bsmlFileName,
        Vector3 localPosition,
        Func<BackgroundController, Transform?> parentResolver,
        bool fullResetTransform = false,
        bool retryUntilFound = false,
        bool reloadOnViewActivate = false,
        bool resetOnViewActivate = false)
    {
        Key = key;
        BsmlFileName = bsmlFileName;
        BsmlResourceName = $"UIEnhancements.UI.BSML.{bsmlFileName}";
        LocalPosition = localPosition;
        ParentResolver = parentResolver;
        FullResetTransform = fullResetTransform;
        RetryUntilFound = retryUntilFound;
        ReloadOnViewActivate = reloadOnViewActivate;
        ResetOnViewActivate = resetOnViewActivate;
    }

    internal static readonly IReadOnlyList<BackgroundDefinition> Definitions = new List<BackgroundDefinition>
    {
        new(
            key: "SongList",
            bsmlFileName: "SongListBackground.bsml",
            localPosition: Vector3.zero,
            parentResolver: c => c.LevelCollectionViewController.transform.Find("LevelCollectionTableView")
                ?? c.LevelCollectionViewController.transform,
            fullResetTransform: true,
            resetOnViewActivate: true),
        new(
            key: "GameplaySettings",
            bsmlFileName: "GameplaySettingsBackground.bsml",
            localPosition: new Vector3(0f, 0f, -5f),
            parentResolver: c => c.GameplaySetupViewController.transform,
            fullResetTransform: true,
            resetOnViewActivate: true),
        new(
            key: "LevelSelection",
            bsmlFileName: "LevelSelectionBackground.bsml",
            localPosition: Vector3.zero,
            parentResolver: c => c.LevelSelectionNavigationController.transform,
            fullResetTransform: true,
            resetOnViewActivate: true),
        new(
            key: "Leaderboard",
            bsmlFileName: "LeaderboardBackground.bsml",
            localPosition: new Vector3(0f, 0f, -5f),
            parentResolver: c => c.TargetResolver.FindViewControllerByName("PlatformLeaderboardViewController", subscribeActivate: true),
            fullResetTransform: true,
            resetOnViewActivate: true),
        new(
            key: "Mods",
            bsmlFileName: "ModsBackground.bsml",
            localPosition: new Vector3(0f, 0f, -5f),
            parentResolver: c => c.TargetResolver.FindViewControllerByName("MenuButtonsViewController", subscribeActivate: true),
            reloadOnViewActivate: true),
        new(
            key: "BeatleaderNews",
            bsmlFileName: "BeatleaderNewsBackground.bsml",
            localPosition: Vector3.zero,
            parentResolver: c => c.TargetResolver.FindViewControllerByTypeFullName("BeatLeader.UI.MainMenu.BeatLeaderNewsViewController"),
            retryUntilFound: true,
            reloadOnViewActivate: true),
        new(
            key: "BSPlusMusic",
            bsmlFileName: "BSPlusMusicBackground.bsml",
            localPosition: Vector3.zero,
            parentResolver: _ => Resources.FindObjectsOfTypeAll<Canvas>()
                .FirstOrDefault(x => x.name == "ChatPlexMod_MenuMusic")?.transform),
        new(
            key: "MainMenu",
            bsmlFileName: "MainMenuBackground.bsml",
            localPosition: Vector3.zero,
            parentResolver: c => c.MainMenuViewController.transform),
        new(
            key: "Avatar",
            bsmlFileName: "AvatarBackground.bsml",
            localPosition: Vector3.zero,
            parentResolver: c => c.TargetResolver.FindViewControllerByTypeFullName(
                "BeatSaber.BeatAvatarAdapter.AvatarEditor.BeatAvatarEditorViewController")),
        new(
            key: "PlayerOptions",
            bsmlFileName: "PlayerOptionsBackground.bsml",
            localPosition: Vector3.zero,
            parentResolver: c => c.TargetResolver.FindViewControllerByName("PlayerOptionsViewController", subscribeActivate: true),
            fullResetTransform: true,
            reloadOnViewActivate: true,
            resetOnViewActivate: true),
        new(
            key: "Settings",
            bsmlFileName: "SettingsBackground.bsml",
            localPosition: Vector3.zero,
            parentResolver: c => c.TargetResolver.FindViewControllerByName("SettingsNavigationController", subscribeActivate: true),
            fullResetTransform: true,
            reloadOnViewActivate: true,
            resetOnViewActivate: true),
        new(
            key: "ModSettings",
            bsmlFileName: "ModSettingsBackground.bsml",
            localPosition: Vector3.zero,
            parentResolver: c => c.TargetResolver.FindViewControllerByTypeFullName(
                ModSettingsViewControllerTypeName,
                subscribeActivate: true),
            fullResetTransform: true,
            reloadOnViewActivate: true,
            resetOnViewActivate: true),
        new(
            key: "Options",
            bsmlFileName: "OptionsBackground.bsml",
            localPosition: Vector3.zero,
            parentResolver: c => c.TargetResolver.FindViewControllerByName("OptionsViewController", subscribeActivate: true),
            resetOnViewActivate: true)
    };
}