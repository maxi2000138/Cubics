using App.Scripts.Infrastructure.GameCore;
using App.Scripts.Libs.StateMachine;
using App.Scripts.Libs.Systems;
using App.Scripts.SceneCubics.States;
using Zenject;

public class InstallerEntryPoint : MonoInstaller
{
  public override void InstallBindings()
  {
    Container.Bind<SystemsGroup>().AsSingle();
    
    Container.Bind<GameState>().To<StateProcessGame>().AsSingle();
    Container.BindInterfacesAndSelfTo<GameStateMachine>().AsSingle();
    
    Container.BindInterfacesAndSelfTo<EntryPointStarter<StateProcessGame>>().AsSingle();
  }
}
