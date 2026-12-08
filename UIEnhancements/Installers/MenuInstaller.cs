using JetBrains.Annotations;
using UIEnhancements.UI;
using UIEnhancements.UI.SettingsFlow;
#if DEBUG
using UIEnhancements.Utils;
#endif
using Zenject;

namespace UIEnhancements.Installers;

[UsedImplicitly]
internal class MenuInstaller : Installer
{
    public override void InstallBindings()
    {
        Container.Bind<BackgroundTargetResolver>().AsSingle();
        Container.Bind<MainMenuAdaptiveSizer>().AsSingle();
        Container.BindInterfacesAndSelfTo<BackgroundController>().AsSingle();
        Container.BindInterfacesAndSelfTo<UIEnhancementsMenuManager>().AsSingle();
        Container.BindInterfacesAndSelfTo<UIEnhancementsSettingsViewController>().FromNewComponentAsViewController().AsSingle();
        Container.Bind<UIEnhancementsFlowCoordinator>().FromNewComponentOnNewGameObject().AsSingle();

#if DEBUG
        Container.BindInterfacesTo<HotReloadManager>().AsSingle();
        Container.BindInterfacesTo<UIInspectorLogger>().AsSingle();
#endif
    }
}