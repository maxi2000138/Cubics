using App.Scripts.Infrastructure.GameCore;
using App.Scripts.Libs.StateMachine;
using App.Scripts.Libs.Systems;
using App.Scripts.SceneCubics.States;
using App.Scripts.SceneCubics.Systems;
using Zenject;
namespace App.Scripts.SceneCubics.Installers
{
  public class InstallerGameEntryPoint : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.Bind<ISystem>().To<CubesScrollDragSystem>().AsSingle();
      Container.Bind<ISystem>().To<CubeDragSystem>().AsSingle();
      Container.Bind<SystemsGroup>().AsSingle();

      Container.Bind<GameState>().To<StateSetupLevel>().AsSingle();
      Container.Bind<GameState>().To<StateProcessGame>().AsSingle();
      Container.BindInterfacesAndSelfTo<GameStateMachine>().AsSingle();
    
      Container.BindInterfacesAndSelfTo<EntryPointStarter<StateSetupLevel>>().AsSingle();
    }
  }
}
