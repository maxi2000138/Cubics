using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubePlace.Validator
{
  public interface ICubePlacementValidator
  {
    bool IsOnTowerArea(Vector2 screenPosition);
    bool IsOnHole(Vector2 screenPosition);
    bool IsInTower(CubeUnit cube, out CubeTowerData towerData);
    bool IsMaxHeightReached();
  }
}