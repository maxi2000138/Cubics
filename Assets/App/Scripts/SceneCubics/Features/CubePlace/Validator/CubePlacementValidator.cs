using System.Linq;
using App.Scripts.Infrastructure.GraphicRaycaster;
using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Service;
using App.Scripts.SceneCubics.Features.CubePlace.Hole;
using App.Scripts.SceneCubics.Features.CubePlace.Validation;
using App.Scripts.SceneCubics.Features.Level;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubePlace.Validator
{

  public class CubePlacementValidator : ICubePlacementValidator
  {
    private readonly LevelModel _levelModel;
    private readonly IGraphicRaycaster _raycaster;
    private readonly ICubeTowerPlacer _towerPlacer;

    public CubePlacementValidator(LevelModel levelModel, IGraphicRaycaster raycaster, ICubeTowerPlacer towerPlacer)
    {
      _levelModel = levelModel;
      _raycaster = raycaster;
      _towerPlacer = towerPlacer;
    }

    public bool IsOnHole(Vector2 screenPosition)
    {
      return _raycaster.RaycastParent<HoleArea>(screenPosition) != null;
    }
    
    public bool IsInTower(CubeUnit cube, out CubeTowerData towerData)
    {
      towerData = _levelModel.TowerCubes.FirstOrDefault(t => t.Cube == cube);
      return towerData != null;
    }

    public bool IsMaxHeightReached() => _towerPlacer.IsMaxHeightReached();
  }
}