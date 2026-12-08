#if DEBUG
using HMUI;
using UnityEngine;
using Zenject;

namespace UIEnhancements.Utils;

internal class UIInspectorLogger : ITickable
{
    public void Tick()
    {
        if (!Input.GetKeyDown(KeyCode.F6)) return;

        Plugin.Log.Info("=================== UI INSPECTOR DUMP START ===================");

        Plugin.Log.Info("--- VIEW CONTROLLERS ---");
        foreach (var vc in Resources.FindObjectsOfTypeAll<ViewController>())
        {
            if (vc.gameObject.activeInHierarchy)
            {
                Plugin.Log.Info($"[ViewController] Name: {vc.name} | Type: {vc.GetType().FullName}");
            }
        }

        Plugin.Log.Info("--- CANVASES ---");
        foreach (var canvas in Resources.FindObjectsOfTypeAll<Canvas>())
        {
            if (canvas.gameObject.activeInHierarchy)
            {
                Plugin.Log.Info($"[Canvas] Name: {canvas.name} | Path: {GetGameObjectPath(canvas.gameObject)}");
            }
        }

        Plugin.Log.Info("=================== UI INSPECTOR DUMP END ===================");
    }

    private static string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        for (Transform? parent = obj.transform.parent; parent != null; parent = parent.parent)
        {
            path = $"{parent.name}/{path}";
        }
        return path;
    }
}
#endif