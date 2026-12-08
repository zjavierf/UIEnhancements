#nullable enable
using System.Reflection;
using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.ViewControllers;
using BeatSaberMarkupLanguage.Parser;
using JetBrains.Annotations;
using UIEnhancements.Configuration;
using UnityEngine;
using Zenject;

namespace UIEnhancements.UI.SettingsFlow;

[HotReload(RelativePathToLayout = @"./ModSettingsView.bsml")]
[ViewDefinition("UIEnhancements.UI.SettingsFlow.ModSettingsView.bsml")]
[UsedImplicitly]
public class UIEnhancementsSettingsViewController : BSMLAutomaticViewController
{
    [UIParams]
    private readonly BSMLParserParams _parserParams = null!;

    private UIEnhancementsFlowCoordinator? _flowCoordinator;
    private static PluginConfig Config => PluginConfig.Instance;

    [Inject]
    public void Construct(UIEnhancementsFlowCoordinator flowCoordinator) => _flowCoordinator = flowCoordinator;

    private static void Reload(string key)
    {
        if (BackgroundController.Instance?.Get(key) is { } inst)
        {
            _ = inst.BuildOrReloadBsml();
        }
    }

    private static void ApplyStyle(string key)
    {
        BackgroundController.Instance?.Get(key)?.ApplyStyleLiveOrRebuild();
    }

    private static void ApplyStyleAll()
    {
        if (BackgroundController.Instance == null) return;
        foreach (var inst in BackgroundController.Instance.All)
        {
            inst.ApplyStyleLiveOrRebuild();
        }
    }

    // --- Enable Toggles ---
    [UIValue("song-list-bg")] public bool EnableSongListBg { get => Config.EnableSongListBackground; set { Config.EnableSongListBackground = value; Reload("SongList"); } }
    [UIValue("settings-bg")] public bool EnableSettingsBg { get => Config.EnableGameplaySettingsBackground; set { Config.EnableGameplaySettingsBackground = value; Reload("GameplaySettings"); } }
    [UIValue("main-bg")] public bool EnableMainBg { get => Config.EnableLevelSelectionBackground; set { Config.EnableLevelSelectionBackground = value; Reload("LevelSelection"); } }
    [UIValue("leaderboard-bg")] public bool EnableLeaderboardBg { get => Config.EnableLeaderboardBackground; set { Config.EnableLeaderboardBackground = value; Reload("Leaderboard"); } }
    [UIValue("beatleader-news-bg")] public bool EnableBeatleaderNewsBg { get => Config.EnableBeatleaderNewsBackground; set { Config.EnableBeatleaderNewsBackground = value; Reload("BeatleaderNews"); } }
    [UIValue("bsplus-music-bg")] public bool EnableBSPlusMusicBg { get => Config.EnableBSPlusMusicBackground; set { Config.EnableBSPlusMusicBackground = value; Reload("BSPlusMusic"); } }
    [UIValue("mods-bg")] public bool EnableModsBg { get => Config.EnableModsBackground; set { Config.EnableModsBackground = value; Reload("Mods"); } }
    [UIValue("main-menu-bg")] public bool EnableMainMenuBg { get => Config.EnableMainMenuBackground; set { Config.EnableMainMenuBackground = value; Reload("MainMenu"); } }
    [UIValue("avatar-bg")] public bool EnableAvatarBg { get => Config.EnableAvatarBackground; set { Config.EnableAvatarBackground = value; Reload("Avatar"); } }
    [UIValue("player-options-bg")] public bool EnablePlayerOptionsBg { get => Config.EnablePlayerOptionsBackground; set { Config.EnablePlayerOptionsBackground = value; Reload("PlayerOptions"); } }
    [UIValue("settings-menu-bg")] public bool EnableSettingsMenuBg { get => Config.EnableSettingsBackground; set { Config.EnableSettingsBackground = value; Reload("Settings"); } }
    [UIValue("mod-settings-bg")] public bool EnableModSettingsBg { get => Config.EnableModSettingsBackground; set { Config.EnableModSettingsBackground = value; Reload("ModSettings"); } }
    [UIValue("options-bg")] public bool EnableOptionsBg { get => Config.EnableOptionsBackground; set { Config.EnableOptionsBackground = value; Reload("Options"); } }

    // --- Main Menu Button Hiding ---
    [UIValue("hide-solo")] public bool HideSolo { get => Config.HideSoloButton; set => Config.HideSoloButton = value; }
    [UIValue("hide-online")] public bool HideOnline { get => Config.HideOnlineButton; set => Config.HideOnlineButton = value; }
    [UIValue("hide-campaign")] public bool HideCampaign { get => Config.HideCampaignButton; set => Config.HideCampaignButton = value; }
    [UIValue("hide-party")] public bool HideParty { get => Config.HidePartyButton; set => Config.HidePartyButton = value; }
    [UIValue("hide-ads")] public bool HideAds { get => Config.HideAdsButton; set => Config.HideAdsButton = value; }
    [UIValue("hide-editor")] public bool HideEditor { get => Config.HideEditorButton; set => Config.HideEditorButton = value; }
    [UIValue("hide-quit")] public bool HideQuit { get => Config.HideQuitButton; set => Config.HideQuitButton = value; }
    [UIValue("hide-options")] public bool HideOptions { get => Config.HideOptionsButton; set => Config.HideOptionsButton = value; }
    [UIValue("hide-how-to-play")] public bool HideHowToPlay { get => Config.HideHowToPlayButton; set => Config.HideHowToPlayButton = value; }

    // --- Global Customization ---
    [UIValue("bg-alpha")] public float BackgroundAlpha { get => Config.BackgroundAlpha; set { Config.BackgroundAlpha = value; ApplyStyleAll(); } }
    [UIValue("bg-color")] public Color BgColor { get => new(Config.BgColorR, Config.BgColorG, Config.BgColorB); set { Config.BgColorR = value.r; Config.BgColorG = value.g; Config.BgColorB = value.b; ApplyStyleAll(); } }
    [UIValue("enable-border")] public bool EnableBorder { get => Config.EnableBorder; set { Config.EnableBorder = value; ApplyStyleAll(); } }
    [UIValue("border-color")] public Color BorderColor { get => new(Config.BorderColorR, Config.BorderColorG, Config.BorderColorB); set { Config.BorderColorR = value.r; Config.BorderColorG = value.g; Config.BorderColorB = value.b; ApplyStyleAll(); } }
    [UIValue("border-alpha")] public float BorderAlpha { get => Config.BorderAlpha; set { Config.BorderAlpha = value; ApplyStyleAll(); } }

    // --- Song List ---
    [UIValue("selective-song-list")] public bool UseSelectiveSongList { get => Config.SongListStyle.UseSelective; set { Config.SongListStyle.UseSelective = value; ApplyStyle("SongList"); } }
    [UIValue("song-list-alpha")] public float SongListAlpha { get => Config.SongListStyle.BackgroundAlpha; set { Config.SongListStyle.BackgroundAlpha = value; ApplyStyle("SongList"); } }
    [UIValue("song-list-color")] public Color SongListColor { get => new(Config.SongListStyle.BgColorR, Config.SongListStyle.BgColorG, Config.SongListStyle.BgColorB); set { Config.SongListStyle.BgColorR = value.r; Config.SongListStyle.BgColorG = value.g; Config.SongListStyle.BgColorB = value.b; ApplyStyle("SongList"); } }
    [UIValue("song-list-enable-border")] public bool SongListEnableBorder { get => Config.SongListStyle.EnableBorder; set { Config.SongListStyle.EnableBorder = value; ApplyStyle("SongList"); } }
    [UIValue("song-list-border-color")] public Color SongListBorderColor { get => new(Config.SongListStyle.BorderColorR, Config.SongListStyle.BorderColorG, Config.SongListStyle.BorderColorB); set { Config.SongListStyle.BorderColorR = value.r; Config.SongListStyle.BorderColorG = value.g; Config.SongListStyle.BorderColorB = value.b; ApplyStyle("SongList"); } }
    [UIValue("song-list-border-alpha")] public float SongListBorderAlpha { get => Config.SongListStyle.BorderAlpha; set { Config.SongListStyle.BorderAlpha = value; ApplyStyle("SongList"); } }

    // --- Gameplay Settings ---
    [UIValue("selective-settings")] public bool UseSelectiveSettings { get => Config.GameplaySettingsStyle.UseSelective; set { Config.GameplaySettingsStyle.UseSelective = value; ApplyStyle("GameplaySettings"); } }
    [UIValue("settings-alpha")] public float SettingsAlpha { get => Config.GameplaySettingsStyle.BackgroundAlpha; set { Config.GameplaySettingsStyle.BackgroundAlpha = value; ApplyStyle("GameplaySettings"); } }
    [UIValue("settings-color")] public Color SettingsColor { get => new(Config.GameplaySettingsStyle.BgColorR, Config.GameplaySettingsStyle.BgColorG, Config.GameplaySettingsStyle.BgColorB); set { Config.GameplaySettingsStyle.BgColorR = value.r; Config.GameplaySettingsStyle.BgColorG = value.g; Config.GameplaySettingsStyle.BgColorB = value.b; ApplyStyle("GameplaySettings"); } }
    [UIValue("settings-enable-border")] public bool SettingsEnableBorder { get => Config.GameplaySettingsStyle.EnableBorder; set { Config.GameplaySettingsStyle.EnableBorder = value; ApplyStyle("GameplaySettings"); } }
    [UIValue("settings-border-color")] public Color SettingsBorderColor { get => new(Config.GameplaySettingsStyle.BorderColorR, Config.GameplaySettingsStyle.BorderColorG, Config.GameplaySettingsStyle.BorderColorB); set { Config.GameplaySettingsStyle.BorderColorR = value.r; Config.GameplaySettingsStyle.BorderColorG = value.g; Config.GameplaySettingsStyle.BorderColorB = value.b; ApplyStyle("GameplaySettings"); } }
    [UIValue("settings-border-alpha")] public float SettingsBorderAlpha { get => Config.GameplaySettingsStyle.BorderAlpha; set { Config.GameplaySettingsStyle.BorderAlpha = value; ApplyStyle("GameplaySettings"); } }

    // --- Level Selection ---
    [UIValue("selective-main")] public bool UseSelectiveMain { get => Config.LevelSelectionStyle.UseSelective; set { Config.LevelSelectionStyle.UseSelective = value; ApplyStyle("LevelSelection"); } }
    [UIValue("main-alpha")] public float MainAlpha { get => Config.LevelSelectionStyle.BackgroundAlpha; set { Config.LevelSelectionStyle.BackgroundAlpha = value; ApplyStyle("LevelSelection"); } }
    [UIValue("main-color")] public Color MainColor { get => new(Config.LevelSelectionStyle.BgColorR, Config.LevelSelectionStyle.BgColorG, Config.LevelSelectionStyle.BgColorB); set { Config.LevelSelectionStyle.BgColorR = value.r; Config.LevelSelectionStyle.BgColorG = value.g; Config.LevelSelectionStyle.BgColorB = value.b; ApplyStyle("LevelSelection"); } }
    [UIValue("main-enable-border")] public bool MainEnableBorder { get => Config.LevelSelectionStyle.EnableBorder; set { Config.LevelSelectionStyle.EnableBorder = value; ApplyStyle("LevelSelection"); } }
    [UIValue("main-border-color")] public Color MainBorderColor { get => new(Config.LevelSelectionStyle.BorderColorR, Config.LevelSelectionStyle.BorderColorG, Config.LevelSelectionStyle.BorderColorB); set { Config.LevelSelectionStyle.BorderColorR = value.r; Config.LevelSelectionStyle.BorderColorG = value.g; Config.LevelSelectionStyle.BorderColorB = value.b; ApplyStyle("LevelSelection"); } }
    [UIValue("main-border-alpha")] public float MainBorderAlpha { get => Config.LevelSelectionStyle.BorderAlpha; set { Config.LevelSelectionStyle.BorderAlpha = value; ApplyStyle("LevelSelection"); } }

    // --- Leaderboard ---
    [UIValue("selective-leaderboard")] public bool UseSelectiveLeaderboard { get => Config.LeaderboardStyle.UseSelective; set { Config.LeaderboardStyle.UseSelective = value; ApplyStyle("Leaderboard"); } }
    [UIValue("leaderboard-alpha")] public float LeaderboardAlpha { get => Config.LeaderboardStyle.BackgroundAlpha; set { Config.LeaderboardStyle.BackgroundAlpha = value; ApplyStyle("Leaderboard"); } }
    [UIValue("leaderboard-color")] public Color LeaderboardColor { get => new(Config.LeaderboardStyle.BgColorR, Config.LeaderboardStyle.BgColorG, Config.LeaderboardStyle.BgColorB); set { Config.LeaderboardStyle.BgColorR = value.r; Config.LeaderboardStyle.BgColorG = value.g; Config.LeaderboardStyle.BgColorB = value.b; ApplyStyle("Leaderboard"); } }
    [UIValue("leaderboard-enable-border")] public bool LeaderboardEnableBorder { get => Config.LeaderboardStyle.EnableBorder; set { Config.LeaderboardStyle.EnableBorder = value; ApplyStyle("Leaderboard"); } }
    [UIValue("leaderboard-border-color")] public Color LeaderboardBorderColor { get => new(Config.LeaderboardStyle.BorderColorR, Config.LeaderboardStyle.BorderColorG, Config.LeaderboardStyle.BorderColorB); set { Config.LeaderboardStyle.BorderColorR = value.r; Config.LeaderboardStyle.BorderColorG = value.g; Config.LeaderboardStyle.BorderColorB = value.b; ApplyStyle("Leaderboard"); } }
    [UIValue("leaderboard-border-alpha")] public float LeaderboardBorderAlpha { get => Config.LeaderboardStyle.BorderAlpha; set { Config.LeaderboardStyle.BorderAlpha = value; ApplyStyle("Leaderboard"); } }

    // --- Mods ---
    [UIValue("selective-mods")] public bool UseSelectiveMods { get => Config.ModsStyle.UseSelective; set { Config.ModsStyle.UseSelective = value; ApplyStyle("Mods"); } }
    [UIValue("mods-alpha")] public float ModsAlpha { get => Config.ModsStyle.BackgroundAlpha; set { Config.ModsStyle.BackgroundAlpha = value; ApplyStyle("Mods"); } }
    [UIValue("mods-color")] public Color ModsColor { get => new(Config.ModsStyle.BgColorR, Config.ModsStyle.BgColorG, Config.ModsStyle.BgColorB); set { Config.ModsStyle.BgColorR = value.r; Config.ModsStyle.BgColorG = value.g; Config.ModsStyle.BgColorB = value.b; ApplyStyle("Mods"); } }
    [UIValue("mods-enable-border")] public bool ModsEnableBorder { get => Config.ModsStyle.EnableBorder; set { Config.ModsStyle.EnableBorder = value; ApplyStyle("Mods"); } }
    [UIValue("mods-border-color")] public Color ModsBorderColor { get => new(Config.ModsStyle.BorderColorR, Config.ModsStyle.BorderColorG, Config.ModsStyle.BorderColorB); set { Config.ModsStyle.BorderColorR = value.r; Config.ModsStyle.BorderColorG = value.g; Config.ModsStyle.BorderColorB = value.b; ApplyStyle("Mods"); } }
    [UIValue("mods-border-alpha")] public float ModsBorderAlpha { get => Config.ModsStyle.BorderAlpha; set { Config.ModsStyle.BorderAlpha = value; ApplyStyle("Mods"); } }

    // --- Beatleader News ---
    [UIValue("selective-beatleader-news")] public bool UseSelectiveBeatleaderNews { get => Config.BeatleaderNewsStyle.UseSelective; set { Config.BeatleaderNewsStyle.UseSelective = value; ApplyStyle("BeatleaderNews"); } }
    [UIValue("beatleader-news-alpha")] public float BeatleaderNewsAlpha { get => Config.BeatleaderNewsStyle.BackgroundAlpha; set { Config.BeatleaderNewsStyle.BackgroundAlpha = value; ApplyStyle("BeatleaderNews"); } }
    [UIValue("beatleader-news-color")] public Color BeatleaderNewsColor { get => new(Config.BeatleaderNewsStyle.BgColorR, Config.BeatleaderNewsStyle.BgColorG, Config.BeatleaderNewsStyle.BgColorB); set { Config.BeatleaderNewsStyle.BgColorR = value.r; Config.BeatleaderNewsStyle.BgColorG = value.g; Config.BeatleaderNewsStyle.BgColorB = value.b; ApplyStyle("BeatleaderNews"); } }
    [UIValue("beatleader-news-enable-border")] public bool BeatleaderNewsEnableBorder { get => Config.BeatleaderNewsStyle.EnableBorder; set { Config.BeatleaderNewsStyle.EnableBorder = value; ApplyStyle("BeatleaderNews"); } }
    [UIValue("beatleader-news-border-color")] public Color BeatleaderNewsBorderColor { get => new(Config.BeatleaderNewsStyle.BorderColorR, Config.BeatleaderNewsStyle.BorderColorG, Config.BeatleaderNewsStyle.BorderColorB); set { Config.BeatleaderNewsStyle.BorderColorR = value.r; Config.BeatleaderNewsStyle.BorderColorG = value.g; Config.BeatleaderNewsStyle.BorderColorB = value.b; ApplyStyle("BeatleaderNews"); } }
    [UIValue("beatleader-news-border-alpha")] public float BeatleaderNewsBorderAlpha { get => Config.BeatleaderNewsStyle.BorderAlpha; set { Config.BeatleaderNewsStyle.BorderAlpha = value; ApplyStyle("BeatleaderNews"); } }

    // --- BS+ Music ---
    [UIValue("selective-bsplus-music")] public bool UseSelectiveBSPlusMusic { get => Config.BSPlusMusicStyle.UseSelective; set { Config.BSPlusMusicStyle.UseSelective = value; ApplyStyle("BSPlusMusic"); } }
    [UIValue("bsplus-music-alpha")] public float BSPlusMusicAlpha { get => Config.BSPlusMusicStyle.BackgroundAlpha; set { Config.BSPlusMusicStyle.BackgroundAlpha = value; ApplyStyle("BSPlusMusic"); } }
    [UIValue("bsplus-music-color")] public Color BSPlusMusicColor { get => new(Config.BSPlusMusicStyle.BgColorR, Config.BSPlusMusicStyle.BgColorG, Config.BSPlusMusicStyle.BgColorB); set { Config.BSPlusMusicStyle.BgColorR = value.r; Config.BSPlusMusicStyle.BgColorG = value.g; Config.BSPlusMusicStyle.BgColorB = value.b; ApplyStyle("BSPlusMusic"); } }
    [UIValue("bsplus-music-enable-border")] public bool BSPlusMusicEnableBorder { get => Config.BSPlusMusicStyle.EnableBorder; set { Config.BSPlusMusicStyle.EnableBorder = value; ApplyStyle("BSPlusMusic"); } }
    [UIValue("bsplus-music-border-color")] public Color BSPlusMusicBorderColor { get => new(Config.BSPlusMusicStyle.BorderColorR, Config.BSPlusMusicStyle.BorderColorG, Config.BSPlusMusicStyle.BorderColorB); set { Config.BSPlusMusicStyle.BorderColorR = value.r; Config.BSPlusMusicStyle.BorderColorG = value.g; Config.BSPlusMusicStyle.BorderColorB = value.b; ApplyStyle("BSPlusMusic"); } }
    [UIValue("bsplus-music-border-alpha")] public float BSPlusMusicBorderAlpha { get => Config.BSPlusMusicStyle.BorderAlpha; set { Config.BSPlusMusicStyle.BorderAlpha = value; ApplyStyle("BSPlusMusic"); } }

    // --- Main Menu ---
    [UIValue("selective-main-menu")] public bool UseSelectiveMainMenu { get => Config.MainMenuStyle.UseSelective; set { Config.MainMenuStyle.UseSelective = value; ApplyStyle("MainMenu"); } }
    [UIValue("main-menu-alpha")] public float MainMenuAlpha { get => Config.MainMenuStyle.BackgroundAlpha; set { Config.MainMenuStyle.BackgroundAlpha = value; ApplyStyle("MainMenu"); } }
    [UIValue("main-menu-color")] public Color MainMenuColor { get => new(Config.MainMenuStyle.BgColorR, Config.MainMenuStyle.BgColorG, Config.MainMenuStyle.BgColorB); set { Config.MainMenuStyle.BgColorR = value.r; Config.MainMenuStyle.BgColorG = value.g; Config.MainMenuStyle.BgColorB = value.b; ApplyStyle("MainMenu"); } }
    [UIValue("main-menu-enable-border")] public bool MainMenuEnableBorder { get => Config.MainMenuStyle.EnableBorder; set { Config.MainMenuStyle.EnableBorder = value; ApplyStyle("MainMenu"); } }
    [UIValue("main-menu-border-color")] public Color MainMenuBorderColor { get => new(Config.MainMenuStyle.BorderColorR, Config.MainMenuStyle.BorderColorG, Config.MainMenuStyle.BorderColorB); set { Config.MainMenuStyle.BorderColorR = value.r; Config.MainMenuStyle.BorderColorG = value.g; Config.MainMenuStyle.BorderColorB = value.b; ApplyStyle("MainMenu"); } }
    [UIValue("main-menu-border-alpha")] public float MainMenuBorderAlpha { get => Config.MainMenuStyle.BorderAlpha; set { Config.MainMenuStyle.BorderAlpha = value; ApplyStyle("MainMenu"); } }

    // --- Avatar ---
    [UIValue("selective-avatar")] public bool UseSelectiveAvatar { get => Config.AvatarStyle.UseSelective; set { Config.AvatarStyle.UseSelective = value; ApplyStyle("Avatar"); } }
    [UIValue("avatar-alpha")] public float AvatarAlpha { get => Config.AvatarStyle.BackgroundAlpha; set { Config.AvatarStyle.BackgroundAlpha = value; ApplyStyle("Avatar"); } }
    [UIValue("avatar-color")] public Color AvatarColor { get => new(Config.AvatarStyle.BgColorR, Config.AvatarStyle.BgColorG, Config.AvatarStyle.BgColorB); set { Config.AvatarStyle.BgColorR = value.r; Config.AvatarStyle.BgColorG = value.g; Config.AvatarStyle.BgColorB = value.b; ApplyStyle("Avatar"); } }
    [UIValue("avatar-enable-border")] public bool AvatarEnableBorder { get => Config.AvatarStyle.EnableBorder; set { Config.AvatarStyle.EnableBorder = value; ApplyStyle("Avatar"); } }
    [UIValue("avatar-border-color")] public Color AvatarBorderColor { get => new(Config.AvatarStyle.BorderColorR, Config.AvatarStyle.BorderColorG, Config.AvatarStyle.BorderColorB); set { Config.AvatarStyle.BorderColorR = value.r; Config.AvatarStyle.BorderColorG = value.g; Config.AvatarStyle.BorderColorB = value.b; ApplyStyle("Avatar"); } }
    [UIValue("avatar-border-alpha")] public float AvatarBorderAlpha { get => Config.AvatarStyle.BorderAlpha; set { Config.AvatarStyle.BorderAlpha = value; ApplyStyle("Avatar"); } }

    // --- Player Options ---
    [UIValue("selective-player-options")] public bool UseSelectivePlayerOptions { get => Config.PlayerOptionsStyle.UseSelective; set { Config.PlayerOptionsStyle.UseSelective = value; ApplyStyle("PlayerOptions"); } }
    [UIValue("player-options-alpha")] public float PlayerOptionsAlpha { get => Config.PlayerOptionsStyle.BackgroundAlpha; set { Config.PlayerOptionsStyle.BackgroundAlpha = value; ApplyStyle("PlayerOptions"); } }
    [UIValue("player-options-color")] public Color PlayerOptionsColor { get => new(Config.PlayerOptionsStyle.BgColorR, Config.PlayerOptionsStyle.BgColorG, Config.PlayerOptionsStyle.BgColorB); set { Config.PlayerOptionsStyle.BgColorR = value.r; Config.PlayerOptionsStyle.BgColorG = value.g; Config.PlayerOptionsStyle.BgColorB = value.b; ApplyStyle("PlayerOptions"); } }
    [UIValue("player-options-enable-border")] public bool PlayerOptionsEnableBorder { get => Config.PlayerOptionsStyle.EnableBorder; set { Config.PlayerOptionsStyle.EnableBorder = value; ApplyStyle("PlayerOptions"); } }
    [UIValue("player-options-border-color")] public Color PlayerOptionsBorderColor { get => new(Config.PlayerOptionsStyle.BorderColorR, Config.PlayerOptionsStyle.BorderColorG, Config.PlayerOptionsStyle.BorderColorB); set { Config.PlayerOptionsStyle.BorderColorR = value.r; Config.PlayerOptionsStyle.BorderColorG = value.g; Config.PlayerOptionsStyle.BorderColorB = value.b; ApplyStyle("PlayerOptions"); } }
    [UIValue("player-options-border-alpha")] public float PlayerOptionsBorderAlpha { get => Config.PlayerOptionsStyle.BorderAlpha; set { Config.PlayerOptionsStyle.BorderAlpha = value; ApplyStyle("PlayerOptions"); } }

    // --- Settings Menu ---
    [UIValue("selective-settings-menu")] public bool UseSelectiveSettingsMenu { get => Config.SettingsStyle.UseSelective; set { Config.SettingsStyle.UseSelective = value; ApplyStyle("Settings"); } }
    [UIValue("settings-menu-alpha")] public float SettingsMenuAlpha { get => Config.SettingsStyle.BackgroundAlpha; set { Config.SettingsStyle.BackgroundAlpha = value; ApplyStyle("Settings"); } }
    [UIValue("settings-menu-color")] public Color SettingsMenuColor { get => new(Config.SettingsStyle.BgColorR, Config.SettingsStyle.BgColorG, Config.SettingsStyle.BgColorB); set { Config.SettingsStyle.BgColorR = value.r; Config.SettingsStyle.BgColorG = value.g; Config.SettingsStyle.BgColorB = value.b; ApplyStyle("Settings"); } }
    [UIValue("settings-menu-enable-border")] public bool SettingsMenuEnableBorder { get => Config.SettingsStyle.EnableBorder; set { Config.SettingsStyle.EnableBorder = value; ApplyStyle("Settings"); } }
    [UIValue("settings-menu-border-color")] public Color SettingsMenuBorderColor { get => new(Config.SettingsStyle.BorderColorR, Config.SettingsStyle.BorderColorG, Config.SettingsStyle.BorderColorB); set { Config.SettingsStyle.BorderColorR = value.r; Config.SettingsStyle.BorderColorG = value.g; Config.SettingsStyle.BorderColorB = value.b; ApplyStyle("Settings"); } }
    [UIValue("settings-menu-border-alpha")] public float SettingsMenuBorderAlpha { get => Config.SettingsStyle.BorderAlpha; set { Config.SettingsStyle.BorderAlpha = value; ApplyStyle("Settings"); } }

    // --- Mod Settings ---
    [UIValue("selective-mod-settings")] public bool UseSelectiveModSettings { get => Config.ModSettingsStyle.UseSelective; set { Config.ModSettingsStyle.UseSelective = value; ApplyStyle("ModSettings"); } }
    [UIValue("mod-settings-alpha")] public float ModSettingsAlpha { get => Config.ModSettingsStyle.BackgroundAlpha; set { Config.ModSettingsStyle.BackgroundAlpha = value; ApplyStyle("ModSettings"); } }
    [UIValue("mod-settings-color")] public Color ModSettingsColor { get => new(Config.ModSettingsStyle.BgColorR, Config.ModSettingsStyle.BgColorG, Config.ModSettingsStyle.BgColorB); set { Config.ModSettingsStyle.BgColorR = value.r; Config.ModSettingsStyle.BgColorG = value.g; Config.ModSettingsStyle.BgColorB = value.b; ApplyStyle("ModSettings"); } }
    [UIValue("mod-settings-enable-border")] public bool ModSettingsEnableBorder { get => Config.ModSettingsStyle.EnableBorder; set { Config.ModSettingsStyle.EnableBorder = value; ApplyStyle("ModSettings"); } }
    [UIValue("mod-settings-border-color")] public Color ModSettingsBorderColor { get => new(Config.ModSettingsStyle.BorderColorR, Config.ModSettingsStyle.BorderColorG, Config.ModSettingsStyle.BorderColorB); set { Config.ModSettingsStyle.BorderColorR = value.r; Config.BorderColorG = value.g; Config.ModSettingsStyle.BorderColorB = value.b; ApplyStyle("ModSettings"); } }
    [UIValue("mod-settings-border-alpha")] public float ModSettingsBorderAlpha { get => Config.ModSettingsStyle.BorderAlpha; set { Config.ModSettingsStyle.BorderAlpha = value; ApplyStyle("ModSettings"); } }

    // --- Options ---
    [UIValue("selective-options")] public bool UseSelectiveOptions { get => Config.OptionsStyle.UseSelective; set { Config.OptionsStyle.UseSelective = value; ApplyStyle("Options"); } }
    [UIValue("options-alpha")] public float OptionsAlpha { get => Config.OptionsStyle.BackgroundAlpha; set { Config.OptionsStyle.BackgroundAlpha = value; ApplyStyle("Options"); } }
    [UIValue("options-color")] public Color OptionsColor { get => new(Config.OptionsStyle.BgColorR, Config.OptionsStyle.BgColorG, Config.OptionsStyle.BgColorB); set { Config.OptionsStyle.BgColorR = value.r; Config.OptionsStyle.BgColorG = value.g; Config.OptionsStyle.BgColorB = value.b; ApplyStyle("Options"); } }
    [UIValue("options-enable-border")] public bool OptionsEnableBorder { get => Config.OptionsStyle.EnableBorder; set { Config.OptionsStyle.EnableBorder = value; ApplyStyle("Options"); } }
    [UIValue("options-border-color")] public Color OptionsBorderColor { get => new(Config.OptionsStyle.BorderColorR, Config.OptionsStyle.BorderColorG, Config.OptionsStyle.BorderColorB); set { Config.OptionsStyle.BorderColorR = value.r; Config.OptionsStyle.BorderColorG = value.g; Config.OptionsStyle.BorderColorB = value.b; ApplyStyle("Options"); } }
    [UIValue("options-border-alpha")] public float OptionsBorderAlpha { get => Config.OptionsStyle.BorderAlpha; set { Config.OptionsStyle.BorderAlpha = value; ApplyStyle("Options"); } }
    
    private static void ReloadAll()
    {
        if (BackgroundController.Instance == null) return;
        foreach (var inst in BackgroundController.Instance.All)
        {
            _ = inst.BuildOrReloadBsml();
        }
    }

    private void RefreshViewValues()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        BSMLParser.Instance.Parse(
            Utilities.GetResourceContent(
                Assembly.GetExecutingAssembly(),
                "UIEnhancements.UI.SettingsFlow.ModSettingsView.bsml"),
            gameObject,
            this);
    }

    [UIAction("resetButton")]
    private void OnResetButtonPressed() => _parserParams.EmitEvent("ShowResetModal");

    [UIAction("ConfirmReset")]
    private void OnConfirmReset()
    {
        Config.ResetToDefaults();
        _parserParams.EmitEvent("HideResetModal");
        RefreshViewValues();
        Patches.MainMenuButtonManager.RefreshMenuButtons();
        ReloadAll();
    }

    [UIAction("CancelReset")]
    private void OnCancelReset() => _parserParams.EmitEvent("HideResetModal");

    [UIAction("BackButton")]
    private void OnBackPressed() => _flowCoordinator?.DismissSelf();
}