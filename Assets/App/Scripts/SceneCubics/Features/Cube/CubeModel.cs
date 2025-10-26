using App.Scripts.SceneCubics.Features.Cube.Data;

namespace App.Scripts.SceneCubics.Features.Cube
{
  public class CubeModel
  {
    public CubeColor Color { get; }
    
    public CubeModel(CubeColor color)
    {
      Color = color;
    }
  }
}