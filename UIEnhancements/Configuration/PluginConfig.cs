using System.Collections.Generic;
using System.Runtime.CompilerServices;
using IPA.Config.Stores;
using UnityEngine;

[assembly: InternalsVisibleTo(GeneratedStore.AssemblyVisibilityTarget)]
namespace UIEnhancements.Configuration;

internal class PanelStyleConfig
{
    public virtual bool UseSelective { get; set; } = false;
    public virtual float BackgroundAlpha { get; set; } = 0.85f;
    public virtual float BgColorR { get; set; } = 0f;
    public virtual float BgColorG { get; set; } = 0f;
    public virtual float BgColorB { get; set; } = 0f;
    public virtual bool EnableBorder { get; set; } = true;
    public virtual float BorderAlpha { get; set; } = 1f;
    public virtual float BorderColorR { get; set; } = 0.65f;
    public virtual float BorderColorG { get; set; } = 0f;
    public virtual float BorderColorB { get; set; } = 0.95f;

    internal float EffectiveBgAlpha => UseSelective ? BackgroundAlpha : PluginConfig.Instance.BackgroundAlpha;

    internal Color EffectiveBgColor => UseSelective
        ? new Color(BgColorR, BgColorG, BgColorB)
        : new Color(PluginConfig.Instance.BgColorR, PluginConfig.Instance.BgColorG, PluginConfig.Instance.BgColorB);

    internal float EffectiveBorderAlpha => (UseSelective ? EnableBorder : PluginConfig.Instance.EnableBorder)
        ? (UseSelective ? BorderAlpha : PluginConfig.Instance.BorderAlpha)
        : 0f;

    internal Color EffectiveBorderColor => UseSelective
        ? new Color(BorderColorR, BorderColorG, BorderColorB)
        : new Color(PluginConfig.Instance.BorderColorR, PluginConfig.Instance.BorderColorG, PluginConfig.Instance.BorderColorB);
}

internal class PluginConfig
{
    public static PluginConfig Instance { get; set; } = null!;

    // Background Enables
    public virtual bool EnableSongListBackground { get; set; } = false;
    public virtual bool EnableGameplaySettingsBackground { get; set; } = true;
    public virtual bool EnableLevelSelectionBackground { get; set; } = true;
    public virtual bool EnableLeaderboardBackground { get; set; } = true;
    public virtual bool EnableModsBackground { get; set; } = true;
    public virtual bool EnableBeatleaderNewsBackground { get; set; } = true;
    public virtual bool EnableBSPlusMusicBackground { get; set; } = true;
    public virtual bool EnableMainMenuBackground { get; set; } = true;
    public virtual bool EnableAvatarBackground { get; set; } = true;
    public virtual bool EnablePlayerOptionsBackground { get; set; } = true;
    public virtual bool EnableSettingsBackground { get; set; } = true;
    public virtual bool EnableModSettingsBackground { get; set; } = true;
    public virtual bool EnableOptionsBackground { get; set; } = true;

    // Main Menu Button Hiding Toggles
    public virtual bool HideSoloButton { get; set; } = false;
    public virtual bool HideOnlineButton { get; set; } = true;
    public virtual bool HideCampaignButton { get; set; } = true;
    public virtual bool HidePartyButton { get; set; } = true;
    public virtual bool HideAdsButton { get; set; } = true;
    public virtual bool HideEditorButton { get; set; } = true;
    public virtual bool HideQuitButton { get; set; } = false;
    public virtual bool HideOptionsButton { get; set; } = false;
    public virtual bool HideHowToPlayButton { get; set; } = false;

    // Global Customization
    public virtual float BackgroundAlpha { get; set; } = 0.85f;
    public virtual float BgColorR { get; set; } = 0f;
    public virtual float BgColorG { get; set; } = 0f;
    public virtual float BgColorB { get; set; } = 0f;

    public virtual bool EnableBorder { get; set; } = true;
    public virtual float BorderAlpha { get; set; } = 1f;
    public virtual float BorderColorR { get; set; } = 0.65f;
    public virtual float BorderColorG { get; set; } = 0f;
    public virtual float BorderColorB { get; set; } = 0.95f;

    // Per-Background Selective Styles
    public virtual PanelStyleConfig SongListStyle { get; set; } = new();
    public virtual PanelStyleConfig GameplaySettingsStyle { get; set; } = new();
    public virtual PanelStyleConfig LevelSelectionStyle { get; set; } = new();
    public virtual PanelStyleConfig LeaderboardStyle { get; set; } = new();
    public virtual PanelStyleConfig ModsStyle { get; set; } = new();
    public virtual PanelStyleConfig BeatleaderNewsStyle { get; set; } = new();
    public virtual PanelStyleConfig BSPlusMusicStyle { get; set; } = new();
    public virtual PanelStyleConfig MainMenuStyle { get; set; } = new();
    public virtual PanelStyleConfig AvatarStyle { get; set; } = new();
    public virtual PanelStyleConfig PlayerOptionsStyle { get; set; } = new();
    public virtual PanelStyleConfig SettingsStyle { get; set; } = new();
    public virtual PanelStyleConfig ModSettingsStyle { get; set; } = new();
    public virtual PanelStyleConfig OptionsStyle { get; set; } = new();

    internal PanelStyleConfig GetStyle(string key) => key switch
    {
        "SongList" => SongListStyle,
        "GameplaySettings" => GameplaySettingsStyle,
        "LevelSelection" => LevelSelectionStyle,
        "Leaderboard" => LeaderboardStyle,
        "Mods" => ModsStyle,
        "BeatleaderNews" => BeatleaderNewsStyle,
        "BSPlusMusic" => BSPlusMusicStyle,
        "MainMenu" => MainMenuStyle,
        "Avatar" => AvatarStyle,
        "PlayerOptions" => PlayerOptionsStyle,
        "Settings" => SettingsStyle,
        "ModSettings" => ModSettingsStyle,
        "Options" => OptionsStyle,
        _ => throw new KeyNotFoundException($"Unknown background style key: {key}")
    };

    internal bool IsEnabled(string key) => key switch
    {
        "SongList" => EnableSongListBackground,
        "GameplaySettings" => EnableGameplaySettingsBackground,
        "LevelSelection" => EnableLevelSelectionBackground,
        "Leaderboard" => EnableLeaderboardBackground,
        "Mods" => EnableModsBackground,
        "BeatleaderNews" => EnableBeatleaderNewsBackground,
        "BSPlusMusic" => EnableBSPlusMusicBackground,
        "MainMenu" => EnableMainMenuBackground,
        "Avatar" => EnableAvatarBackground,
        "PlayerOptions" => EnablePlayerOptionsBackground,
        "Settings" => EnableSettingsBackground,
        "ModSettings" => EnableModSettingsBackground,
        "Options" => EnableOptionsBackground,
        _ => false
    };

    internal void SetEnabled(string key, bool value)
    {
        switch (key)
        {
            case "SongList": EnableSongListBackground = value; break;
            case "GameplaySettings": EnableGameplaySettingsBackground = value; break;
            case "LevelSelection": EnableLevelSelectionBackground = value; break;
            case "Leaderboard": EnableLeaderboardBackground = value; break;
            case "Mods": EnableModsBackground = value; break;
            case "BeatleaderNews": EnableBeatleaderNewsBackground = value; break;
            case "BSPlusMusic": EnableBSPlusMusicBackground = value; break;
            case "MainMenu": EnableMainMenuBackground = value; break;
            case "Avatar": EnableAvatarBackground = value; break;
            case "PlayerOptions": EnablePlayerOptionsBackground = value; break;
            case "Settings": EnableSettingsBackground = value; break;
            case "ModSettings": EnableModSettingsBackground = value; break;
            case "Options": EnableOptionsBackground = value; break;
        }
    }
    
    internal void ResetToDefaults()
        {
            EnableSongListBackground = false;
            EnableGameplaySettingsBackground = true;
            EnableLevelSelectionBackground = true;
            EnableLeaderboardBackground = true;
            EnableModsBackground = true;
            EnableBeatleaderNewsBackground = true;
            EnableBSPlusMusicBackground = true;
            EnableMainMenuBackground = true;
            EnableAvatarBackground = true;
            EnablePlayerOptionsBackground = true;
            EnableSettingsBackground = true;
            EnableModSettingsBackground = true;
            EnableOptionsBackground = true;

            HideSoloButton = false;
            HideOnlineButton = true;
            HideCampaignButton = true;
            HidePartyButton = true;
            HideAdsButton = true;
            HideEditorButton = true;
            HideQuitButton = false;
            HideOptionsButton = false;
            HideHowToPlayButton = false;

            BackgroundAlpha = 0.85f;
            BgColorR = 0f;
            BgColorG = 0f;
            BgColorB = 0f;

            EnableBorder = true;
            BorderAlpha = 1f;
            BorderColorR = 0.65f;
            BorderColorG = 0f;
            BorderColorB = 0.95f;

            ResetPanelStyle(SongListStyle);
            ResetPanelStyle(GameplaySettingsStyle);
            ResetPanelStyle(LevelSelectionStyle);
            ResetPanelStyle(LeaderboardStyle);
            ResetPanelStyle(ModsStyle);
            ResetPanelStyle(BeatleaderNewsStyle);
            ResetPanelStyle(BSPlusMusicStyle);
            ResetPanelStyle(MainMenuStyle);
            ResetPanelStyle(AvatarStyle);
            ResetPanelStyle(PlayerOptionsStyle);
            ResetPanelStyle(SettingsStyle);
            ResetPanelStyle(ModSettingsStyle);
            ResetPanelStyle(OptionsStyle);
        }

        private static void ResetPanelStyle(PanelStyleConfig style)
        {
            style.UseSelective = false;
            style.BackgroundAlpha = 0.85f;
            style.BgColorR = 0f;
            style.BgColorG = 0f;
            style.BgColorB = 0f;
            style.EnableBorder = true;
            style.BorderAlpha = 1f;
            style.BorderColorR = 0.65f;
            style.BorderColorG = 0f;
            style.BorderColorB = 0.95f;
        }

    public virtual void OnChanged()
    {
    }
}