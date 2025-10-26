using App.Scripts.SceneCubics.Features.Cube.View;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Cube
{
  public class CubeUnit
  {
    public CubeModel Model { get; }
    public CubeView View { get; private set; }
    public Rect Rect { get; set; }

    public CubeUnit(CubeModel cubeModel)
    {
      Model = cubeModel;
    }
    
    public void UpdateView(CubeView cubeView)
    {
      View = cubeView;
    }
  }
}