using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Cube.View.Factory
{
  public interface ICubeViewFactory
  {
    CubeView CreateCubeView(CubeModel cubeModel, Rect rect, Transform parent);
  }
}