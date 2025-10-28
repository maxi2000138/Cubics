using App.Scripts.SceneCubics.Features.Camera;
using App.Scripts.SceneCubics.Features.Cube.View;
using App.Scripts.SceneCubics.Features.Cube.View.Factory;
using App.Scripts.SceneCubics.Features.CubeDrag.View;
using App.Scripts.SceneCubics.Features.CubePlace.Logger.View;
using App.Scripts.SceneCubics.Features.CubeScroll;
using UnityEngine;
using Zenject;

namespace App.Scripts.SceneCubics.Installers
{
  public class InstallerGameViews : MonoInstaller
  {
    [SerializeField] private CubeView _cubeViewPrefab;
    [SerializeField] private CubeScrollView _cubeScrollView;
    [SerializeField] private DragParent _dragParent;
    [SerializeField] private ViewCamera _viewCamera;
    [SerializeField] private CubePlaceLogView _cubePlaceLogView;
    
    public override void InstallBindings()
    {
      Container.Bind<ICubeViewFactory>().To<CubeViewFactory>().AsSingle().WithArguments(_cubeViewPrefab);
      
      Container.Bind<CubeScrollView>().FromInstance(_cubeScrollView).AsSingle();
      Container.Bind<DragParent>().FromInstance(_dragParent).AsSingle();
      Container.Bind<ViewCamera>().FromInstance(_viewCamera).AsSingle();
      Container.Bind<CubePlaceLogView>().FromInstance(_cubePlaceLogView).AsSingle();
    }
  }
}