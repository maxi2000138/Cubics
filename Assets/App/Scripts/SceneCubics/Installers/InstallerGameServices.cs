using App.Scripts.Infrastructure.GraphicRaycaster;
using App.Scripts.Infrastructure.Progress;
using App.Scripts.Infrastructure.SaveLoad;
using App.Scripts.SceneCubics.Features.CubeDrag.Service;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Service;
using App.Scripts.SceneCubics.Features.CubePlace.Logger;
using App.Scripts.SceneCubics.Features.CubePlace.Validation;
using App.Scripts.SceneCubics.Features.CubePlace.Validator;
using App.Scripts.SceneCubics.Features.Factory;
using Zenject;

namespace App.Scripts.SceneCubics.Installers
{
  public class InstallerGameServices : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.Bind<IGameFactory>().To<GameFactory>().AsSingle();
      Container.Bind<IGraphicRaycaster>().To<GraphicRaycaster>().AsSingle();
      Container.Bind<ICubeDragService>().To<CubeDragService>().AsSingle();
      Container.Bind<ICubeTowerPlacer>().To<CubeTowerPlacer>().AsSingle();
      Container.Bind<ICubePlacementValidator>().To<CubePlacementValidator>().AsSingle();
      Container.Bind<ICubePlaceLogger>().To<CubePlaceLogger>().AsSingle();
    }
  }
}
