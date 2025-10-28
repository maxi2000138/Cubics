using App.Scripts.Infrastructure.Progress;
using App.Scripts.Infrastructure.SaveLoad;
﻿using App.Scripts.Infrastructure.Localization;
using App.Scripts.Infrastructure.StaticData;
using App.Scripts.Libs.Configs.Loader;
using Zenject;

namespace App.Scripts.Infrastructure.Installers
{
  public class InstallerProjectServices : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.Bind<IStaticDataService>().To<StaticDataService>().AsSingle();
      Container.Bind<IProgressService>().To<ProgressService>().AsSingle();
      Container.Bind<ILocalizationService>().To<LocalizationService>().AsSingle();
      Container.Bind<ISaveLoadService>().To<PlayerPrefsSaveLoadService>().AsSingle();
      
      Container.Bind<IConfigsLoader>().To<ConfigsLoader>().AsSingle();
    }
  }
}