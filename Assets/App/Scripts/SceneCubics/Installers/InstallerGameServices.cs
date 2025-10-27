using App.Scripts.SceneCubics.Features.CubeDrag;
using App.Scripts.SceneCubics.Features.Factory;
using Zenject;

namespace App.Scripts.SceneCubics.Installers
{
  public class InstallerGameServices : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.Bind<IGameFactory>().To<GameFactory>().AsSingle();
      Container.Bind<ICubeDragService>().To<CubeDragService>().AsSingle();
    }
  }
}