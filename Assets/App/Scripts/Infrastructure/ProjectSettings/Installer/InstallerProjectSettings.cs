using App.Scripts.Infrastructure.ProjectSettings.Config;
using UnityEngine;
using Zenject;

namespace App.Scripts.Infrastructure.ProjectSettings.Installer
{
  public class InstallerProjectSettings : MonoInstaller
  {
    [SerializeField] private ConfigProjectSettings _configProjectSettings;
    
    public override void InstallBindings()
    {
      Container.Bind<IInitializable>().To<SetupProjectSettings>().AsSingle().WithArguments(_configProjectSettings);
    }
  }
}
