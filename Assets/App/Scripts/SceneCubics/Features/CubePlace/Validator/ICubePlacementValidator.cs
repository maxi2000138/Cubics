using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubePlace.Validation
{
  public interface ICubePlacementValidator
  {
    bool IsOnHole(Vector2 screenPosition);
    bool IsInTower(CubeUnit cube, out CubeTowerData towerData);
    bool IsMaxHeightReached();
  }
}