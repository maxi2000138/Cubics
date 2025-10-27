using App.Scripts.SceneCubics.Features.Cube;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Factory
{
  public interface IGameFactory
  { 
    CubeUnit CreateCube(CubeModel cubeModel, Rect rect, Transform parent = null);
    CubeUnit CreateCube(CubeModel cubeModel, Vector2 cubeSize);
    void RemoveCube(CubeUnit cubeUnit);
  }
}