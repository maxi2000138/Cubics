using App.Scripts.Infrastructure.Progress;
using App.Scripts.Infrastructure.SaveLoad;
using App.Scripts.Infrastructure.StaticData;
using App.Scripts.Libs.StateMachine;
using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.Cube.Data;
using App.Scripts.SceneCubics.Features.CubeDrag.View;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data;
using App.Scripts.SceneCubics.Features.CubeScroll;
using App.Scripts.SceneCubics.Features.Factory;
using App.Scripts.SceneCubics.Features.Level;
using App.Scripts.SceneCubics.Features.Level.Config;
using UnityEngine;

namespace App.Scripts.SceneCubics.States
{
  public class StateSetupLevel : GameState
  {
    private readonly IStaticDataService _staticData;
    private readonly CubeScrollView _cubeScrollView;
    private readonly IGameFactory _gameFactory;
    private readonly LevelModel _levelModel;
    private readonly DragParent _dragParent;
    private readonly IProgressService _progress;

    private LevelInfo LevelInfo => _staticData.LevelInfo.Data;

    public StateSetupLevel(IStaticDataService staticData, CubeScrollView cubeScrollView, 
      IGameFactory gameFactory, LevelModel levelModel, DragParent dragParent, IProgressService progress)
    {
      _staticData = staticData;
      _cubeScrollView = cubeScrollView;
      _gameFactory = gameFactory;
      _levelModel = levelModel;
      _dragParent = dragParent;
      _progress = progress;
    }
    
    public override void OnEnterState()
    {
      SpawnPaletteCubes();
      SpawnTowerCubes();
      
      StateMachine.ChangeState<StateProcessGame>();
    }
    private void SpawnPaletteCubes()
    {
      foreach (var cubeColor in LevelInfo.Cubes)
      {
        var cubeModel = new CubeModel(cubeColor);
        var cube = _gameFactory.CreateCube(cubeModel, LevelInfo.CubeSize);

        _cubeScrollView.AddCube(cube);
      }

      _levelModel.SubscribeCubeScrollView(_cubeScrollView);
    }

    private void SpawnTowerCubes()
    {
      foreach (var entry in _progress.TowerData.Entries)
      {
        var model = new CubeModel(entry.Color);
        var rect = new Rect(new Vector2(entry.x, entry.y), LevelInfo.CubeSize);
        var cube = _gameFactory.CreateCube(model, rect, _dragParent.transform);
        _levelModel.AddTowerCube(new CubeTowerData(cube, rect.position));
      }
    }
  }
}
