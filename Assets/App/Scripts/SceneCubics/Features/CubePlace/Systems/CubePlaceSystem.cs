using System.Linq;
using App.Scripts.Infrastructure.GraphicRaycaster;
using App.Scripts.Infrastructure.Progress;
using App.Scripts.Libs.Systems;
using App.Scripts.SceneCubics.Features.Camera;
using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.CubeDrag.Data;
using App.Scripts.SceneCubics.Features.CubeDrag.View;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Service;
using App.Scripts.SceneCubics.Features.CubePlace.Logger;
using App.Scripts.SceneCubics.Features.CubePlace.Validator;
using App.Scripts.SceneCubics.Features.Factory;
using App.Scripts.SceneCubics.Features.Level;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubePlace.Systems
{
  public class CubePlaceSystem : ISystem
  {
    private readonly LevelModel _levelModel;
    private readonly ICubeTowerPlacer _towerPlacer;
    private readonly ICubePlacementValidator _validator;
    private readonly IGameFactory _factory;
    private readonly IProgressService _progress;
    private readonly ICubePlaceLogger _logger;
    private readonly DragParent _dragParent;
    private readonly ViewCamera _viewCamera;

    private CompositeDisposable _disposable;

    public CubePlaceSystem(
      LevelModel levelModel,
      ICubeTowerPlacer towerPlacer,
      ICubePlacementValidator validator,
      IGameFactory factory,
      IProgressService progress,
      ICubePlaceLogger logger,
      DragParent dragParent,
      ViewCamera viewCamera)
    {
      _levelModel = levelModel;
      _towerPlacer = towerPlacer;
      _validator = validator;
      _factory = factory;
      _progress = progress;
      _logger = logger;
      _dragParent = dragParent;
      _viewCamera = viewCamera;
    }

    public void Init()
    {
      _disposable = new CompositeDisposable();

      _levelModel.OnCubeDrag
        .Where(x => x.dragEvent.Type == DragEventType.End)
        .Subscribe(data => OnEndDragAsync(data).Forget())
        .AddTo(_disposable);
    }

    public void Tick(float deltaTime) { }

    public void Cleanup() => _disposable?.Dispose();

    private async UniTask OnEndDragAsync((CubeUnit cube, DragEvent dragEvent) data)
    {
      var cube = data.cube;
      var position = data.dragEvent.Position;

      if (await TryHandleTowerPlacement(cube, position)) return;
      if (await TryHandleHoleInteraction(cube, position)) return;
      if (await TryHandleReturnToTower(cube)) return;

      await HandleUnplacedCubeRemoval(cube);
    }


    private async UniTask<bool> TryHandleTowerPlacement(CubeUnit cube, Vector2 position)
    {
      if(_validator.IsOnTowerArea(position) == false)
        return false;
      
      if (_towerPlacer.TryPlaceCube(cube, position) == false)
        return false;

      _logger.LogCubePlaced();

      if (_validator.IsMaxHeightReached())
        _logger.LogHeightLimit();

      _progress.UpdateTowerAndSave(_levelModel.TowerCubes);
      return true;
    }

    private async UniTask<bool> TryHandleHoleInteraction(CubeUnit cube, Vector2 position)
    {
      if (_validator.IsOnHole(position) == false)
        return false;

      if (_validator.IsInTower(cube, out _))
        _towerPlacer.RemoveFromTowerAndCollapse(cube);

      _logger.LogCubeRemovedInHole();

      if (_viewCamera.ScreenPointToLocalPointInRectangle(_dragParent.rectTransform, position, out var localTo))
        await cube.View.JumpIntoHole(localTo);

      _factory.RemoveCube(cube);
      _progress.UpdateTowerAndSave(_levelModel.TowerCubes);
      return true;
    }

    private async UniTask<bool> TryHandleReturnToTower(CubeUnit cube)
    {
      if (_validator.IsInTower(cube, out var towerData) == false)
        return false;

      _logger.LogCubeReturnedToTower();
      await ReturnCubeToTower(cube, towerData);
      return true;
    }

    private async UniTask HandleUnplacedCubeRemoval(CubeUnit cube)
    {
      _logger.LogRemoveUnplacedCube();
      await cube.View.Disappear();
      _factory.RemoveCube(cube);
    }

    private async UniTask ReturnCubeToTower(CubeUnit cube, CubeTowerData towerData)
    {
      cube.UpdatePosition(towerData.Position);
      await cube.View.FallDownTo(towerData.Position);
    }
  }
}