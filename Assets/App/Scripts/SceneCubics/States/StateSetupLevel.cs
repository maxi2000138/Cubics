using App.Scripts.Infrastructure.StaticData;
using App.Scripts.Libs.StateMachine;
using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.Cube.Data;
using App.Scripts.SceneCubics.Features.CubeScroll;
using App.Scripts.SceneCubics.Features.Factory;
using App.Scripts.SceneCubics.Features.Level;
using App.Scripts.SceneCubics.Features.Level.Config;

namespace App.Scripts.SceneCubics.States
{
  public class StateSetupLevel : GameState
  {
    private readonly IStaticDataService _staticData;
    private readonly CubeScrollView _cubeScrollView;
    private readonly IGameFactory _gameFactory;
    private readonly LevelModel _levelModel;

    private LevelInfo LevelInfo => _staticData.LevelInfo.Data;

    public StateSetupLevel(IStaticDataService staticData, CubeScrollView cubeScrollView, 
      IGameFactory gameFactory, LevelModel levelModel)
    {
      _staticData = staticData;
      _cubeScrollView = cubeScrollView;
      _gameFactory = gameFactory;
      _levelModel = levelModel;
    }
    
    public override void OnEnterState()
    {
      foreach (var cubeColor in LevelInfo.Cubes)
      {
        var cubeModel = new CubeModel(cubeColor);
        var cube = _gameFactory.CreateCube(cubeModel, LevelInfo.CubeSize);

        _cubeScrollView.AddCube(cube);
      }
      
      _levelModel.SubscribeCubeScrollView(_cubeScrollView);
      
      StateMachine.ChangeState<StateProcessGame>();
    }
  }
}