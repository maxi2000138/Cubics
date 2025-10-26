using App.Scripts.SceneCubics.Features.Factory;
using Zenject;

namespace App.Scripts.SceneCubics.Installers
{
  public class InstallerGameServices : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.Bind<IGameFactory>().To<GameFactory>().AsSingle();
    }
  }
}