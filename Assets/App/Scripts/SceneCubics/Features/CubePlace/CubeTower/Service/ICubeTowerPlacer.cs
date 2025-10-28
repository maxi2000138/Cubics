using App.Scripts.SceneCubics.Features.Cube;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Service
{
  public interface ICubeTowerPlacer
  {
    public bool TryPlaceCube(CubeUnit cube, Vector2 screenPoint);
    public void RemoveFromTowerAndCollapse(CubeUnit cube);
    public bool IsMaxHeightReached();
  }
}
