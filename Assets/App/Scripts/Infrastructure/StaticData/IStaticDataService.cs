using App.Scripts.SceneCubics.Features.Cube.Config;
using App.Scripts.SceneCubics.Features.Level.Config;

namespace App.Scripts.Infrastructure.StaticData
{
  public interface IStaticDataService
  {
    CubesInfoConfig CubesInfo { get; }
    LevelInfoConfig LevelInfo { get; }
    void LoadAll();
  }
}