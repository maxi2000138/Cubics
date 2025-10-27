using App.Scripts.Infrastructure.GameCore;
using App.Scripts.Libs.StateMachine;
using App.Scripts.SceneCubics.States;
using Zenject;
namespace App.Scripts.SceneCubics.Installers
{
  public class InstallerGameEntryPoint : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.Bind<GameState>().To<StateSetupLevel>().AsSingle();
      Container.Bind<GameState>().To<StateProcessGame>().AsSingle();
      Container.BindInterfacesAndSelfTo<GameStateMachine>().AsSingle();
    
      Container.BindInterfacesAndSelfTo<EntryPointStarter<StateSetupLevel>>().AsSingle();
    }
  }
}
