using App.Scripts.Infrastructure.ProjectSettings.Config;
using App.Scripts.Infrastructure.ProjectSetup;
using UnityEngine;
using Zenject;

namespace App.Scripts.Infrastructure.Installers
{
  public class InstallerProjectSetup : MonoInstaller
  {
    [SerializeField] private ConfigProjectSettings _configProjectSettings;
    
    override public void InstallBindings()
    { 
      Container.BindInterfacesAndSelfTo<ProjectSetuper>().AsSingle().WithArguments(_configProjectSettings);
    } 
  }
}