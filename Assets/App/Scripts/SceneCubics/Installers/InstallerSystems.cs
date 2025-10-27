using App.Scripts.Libs.Systems;
using App.Scripts.SceneCubics.Systems;
using Zenject;

namespace App.Scripts.SceneCubics.Installers
{
  public class InstallerSystems : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.Bind<ISystem>().To<CubesScrollDragSystem>().AsSingle();
      Container.Bind<ISystem>().To<CubeDragSystem>().AsSingle();
      Container.Bind<SystemsGroup>().AsSingle();
    }
  }
}