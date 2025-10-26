using App.Scripts.SceneCubics.Features.Cube.Factory;
using App.Scripts.SceneCubics.Features.Cube.View;
using App.Scripts.SceneCubics.Features.CubeScroll;
using UnityEngine;
using Zenject;

namespace App.Scripts.SceneCubics.Installers
{
  public class InstallerGameViews : MonoInstaller
  {
    [SerializeField] private CubeView _cubeViewPrefab;
    [SerializeField] private CubeScrollView _cubeScrollView;
    
    public override void InstallBindings()
    {
      Container.Bind<ICubeViewFactory>().To<CubeViewFactory>().AsSingle().WithArguments(_cubeViewPrefab);
      
      Container.Bind<CubeScrollView>().FromInstance(_cubeScrollView).AsSingle();
    }
  }
}