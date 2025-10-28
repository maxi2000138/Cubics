using System.Linq;
using App.Scripts.Infrastructure.GraphicRaycaster;
using App.Scripts.Infrastructure.Progress;
using App.Scripts.Libs.Systems;
using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.CubeDrag.Data;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Service;
using App.Scripts.SceneCubics.Features.CubePlace.Hole;
using App.Scripts.SceneCubics.Features.CubePlace.Logger;
using App.Scripts.SceneCubics.Features.Factory;
using App.Scripts.SceneCubics.Features.Level;
using R3;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubePlace.Systems
{
  public class CubePlaceSystem : ISystem
  {
    private readonly LevelModel _levelModel;
    private readonly ICubeTowerPlacer _cubeTowerPlacer;
    private readonly IGameFactory _gameFactory;
    private readonly IGraphicRaycaster _raycaster;
    private readonly IProgressService _progress;
    private readonly ICubePlaceLogger _cubePlaceLogger;
    private CompositeDisposable _disposable;

    public CubePlaceSystem(
      LevelModel levelModel,
      ICubeTowerPlacer cubeTowerPlacer,
      IGameFactory gameFactory,
      IGraphicRaycaster raycaster,
      ICubePlaceLogger cubePlaceLogger,
      IProgressService progress)
    {
      _levelModel = levelModel;
      _cubeTowerPlacer = cubeTowerPlacer;
      _gameFactory = gameFactory;
      _raycaster = raycaster;
      _progress = progress;
      _cubePlaceLogger = cubePlaceLogger;
    }

    public void Init()
    {
      _disposable = new CompositeDisposable();
      _levelModel.OnCubeDrag
        .Where(x => x.dragEvent.Type == DragEventType.End)
        .Subscribe(OnEndDrag)
        .AddTo(_disposable);
    }

    public void Tick(float deltaTime) { }

    public void Cleanup()
    {
      _disposable.Dispose();
    }

    private void OnEndDrag((CubeUnit cube, DragEvent dragEvent) data)
    {
      var cube = data.cube;
      var position = data.dragEvent.Position;
      var inTower = TryGetTowerData(cube, out var towerData);

      if (TryPlaceOnTower(cube, position))
      {
        _cubePlaceLogger.LogCubePlaced();
        
        if (MaxHeightLimitReached())
          _cubePlaceLogger.LogHeightLimit();

        _progress.UpdateTowerAndSave(_levelModel.TowerCubes);
        return;
      }

      if (IsOnHole(position))
      {
        if (inTower) 
          _cubeTowerPlacer.RemoveFromTowerAndCollapse(cube);
        
        _gameFactory.RemoveCube(cube);

        _cubePlaceLogger.LogCubeRemovedInHole();
        _progress.UpdateTowerAndSave(_levelModel.TowerCubes);
        return;
      }

      if (inTower)
      {
        ReturnCubeToTower(cube, towerData);
        _cubePlaceLogger.LogCubeReturnedToTower();
        return;
      }

      _cubePlaceLogger.LogRemoveUnplacedCube();
      RemoveUnplacedCube(cube);
    }

    private bool TryPlaceOnTower(CubeUnit cube, Vector2 position) => _cubeTowerPlacer.TryPlaceCube(cube, position);
    private bool MaxHeightLimitReached() => _cubeTowerPlacer.IsMaxHeightReached();

    private bool TryRemoveInHole(CubeUnit cube, Vector2 position, bool inTower)
    {
      if (IsOnHole(position) == false)
        return false;
      
      if (inTower)
        _cubeTowerPlacer.RemoveFromTowerAndCollapse(cube);

      _gameFactory.RemoveCube(cube);
      return true;
    }

    private bool TryGetTowerData(CubeUnit cube, out CubeTowerData towerData)
    {
      towerData = _levelModel.TowerCubes.FirstOrDefault(t => t.Cube == cube);
      return towerData != null;
    }

    private bool IsOnHole(Vector2 position) => _raycaster.RaycastParent<HoleArea>(position) != null;
    private void ReturnCubeToTower(CubeUnit cube, CubeTowerData towerData) => cube.MoveTo(towerData.Position);
    private void RemoveUnplacedCube(CubeUnit cube) => _gameFactory.RemoveCube(cube);
  }
}
