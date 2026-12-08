#if DEBUG
using UIEnhancements.UI;
using UnityEngine;
using Zenject;

namespace UIEnhancements.Utils;

internal class HotReloadManager : ITickable
{
    public void Tick()
    {
        if (!Input.GetKeyDown(KeyCode.F5) || BackgroundController.Instance == null) return;

        Plugin.Log.Info("[UIEnhancements] F5 pressed! Hot-reloading all BSML layouts...");
        foreach (var instance in BackgroundController.Instance.All)
        {
            _ = instance.BuildOrReloadBsml();
        }
    }
}
#endif