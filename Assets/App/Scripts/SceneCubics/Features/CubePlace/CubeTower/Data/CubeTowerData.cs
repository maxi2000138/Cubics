using App.Scripts.SceneCubics.Features.Cube;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data
{
  public class CubeTowerData
  {
    public CubeUnit Cube { get; }
    public Vector2 Position { get; set; }

    public CubeTowerData(CubeUnit cube, Vector2 position)
    {
      Cube = cube;
      Position = position;
    }
  }
}
