using App.Scripts.SceneCubics.Features.Cube.View;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Cube.Factory
{
  public interface ICubeViewFactory
  {
    CubeView CreateCubeView(CubeModel cubeModel, Rect rect);
  }
}