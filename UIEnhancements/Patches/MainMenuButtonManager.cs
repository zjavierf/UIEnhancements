#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UIEnhancements.Configuration;
using UIEnhancements.UI;
using UnityEngine;
using UnityEngine.UI;

namespace UIEnhancements.Patches;

[HarmonyPatch(typeof(MainMenuViewController), "DidActivate")]
internal static class MainMenuButtonManager
{
    private static readonly (string FieldName, Func<PluginConfig, bool> IsHidden)[] ButtonMappings =
    {
        ("_soloButton", c => c.HideSoloButton),
        ("_multiplayerButton", c => c.HideOnlineButton),
        ("_campaignButton", c => c.HideCampaignButton),
        ("_partyButton", c => c.HidePartyButton),
        ("_beatmapEditorButton", c => c.HideEditorButton),
        ("_quitButton", c => c.HideQuitButton),
        ("_optionsButton", c => c.HideOptionsButton),
        ("_howToPlayButton", c => c.HideHowToPlayButton)
    };

    private static Dictionary<string, Component>? _cachedComponents;

    private static void Postfix(MainMenuViewController __instance)
    {
        ToggleMenuElements(__instance);

        if (BackgroundController.Instance?.Get("MainMenu") is { } mainMenuBg)
        {
            _ = mainMenuBg.BuildOrReloadBsml();
        }
    }

    private static void ToggleMenuElements(MainMenuViewController controller)
    {
        if (controller == null) return;

        var settings = PluginConfig.Instance;
        _cachedComponents ??= new Dictionary<string, Component>();

        foreach (var (fieldName, isHidden) in ButtonMappings)
        {
            if (!_cachedComponents.TryGetValue(fieldName, out var comp) || comp == null)
            {
                var btn = Traverse.Create(controller).Field(fieldName)?.GetValue<Button>();
                if (btn != null)
                {
                    _cachedComponents[fieldName] = btn;
                    comp = btn;
                }
            }

            if (comp != null)
            {
                comp.gameObject.SetActive(!isHidden(settings));
            }
        }

        if (!_cachedComponents.TryGetValue("_musicPackPromoBanner", out var promoComp) || promoComp == null)
        {
            var found = Traverse.Create(controller).Field("_musicPackPromoBanner")?.GetValue<Component>();
            if (found != null)
            {
                _cachedComponents["_musicPackPromoBanner"] = found;
                promoComp = found;
            }
        }

        if (promoComp != null)
        {
            promoComp.gameObject.SetActive(!settings.HideAdsButton);
        }

        Canvas.ForceUpdateCanvases();
        BackgroundController.Instance?.AdaptiveSizer.ApplyMainMenuAdaptiveSize();
    }
    
    internal static void RefreshMenuButtons()
    {
        var controller = Resources.FindObjectsOfTypeAll<MainMenuViewController>().FirstOrDefault();
        if (controller != null)
        {
            ToggleMenuElements(controller);
        }
    }
}