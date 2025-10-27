using App.Scripts.Libs.Systems;
using App.Scripts.SceneCubics.Features.CubeDrag.Systems;
using App.Scripts.SceneCubics.Features.CubePlace.Systems;
using App.Scripts.SceneCubics.Features.CubeScroll.Systems;
using Zenject;

namespace App.Scripts.SceneCubics.Installers
{
  public class InstallerSystems : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.Bind<ISystem>().To<CubesScrollDragSystem>().AsSingle();
      Container.Bind<ISystem>().To<CubeDragSystem>().AsSingle();
      Container.Bind<ISystem>().To<CubePlaceSystem>().AsSingle();
      Container.Bind<SystemsGroup>().AsSingle();
    }
  }
}