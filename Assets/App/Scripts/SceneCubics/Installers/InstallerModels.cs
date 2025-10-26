using App.Scripts.SceneCubics.Features.Level;
using Zenject;

namespace App.Scripts.SceneCubics.Installers
{
  public class InstallerModels : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.Bind<LevelModel>().AsSingle();
    }
  }
}