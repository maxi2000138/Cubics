using App.Scripts.SceneCubics.Features.Cube;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Factory
{
  public interface IGameFactory
  {
    CubeUnit CreatePaletteCube(CubeModel cubeModel, Vector2 cubeSize);
    CubeUnit CreateGameCube(CubeModel cubeModel, Rect rect);
  }
}