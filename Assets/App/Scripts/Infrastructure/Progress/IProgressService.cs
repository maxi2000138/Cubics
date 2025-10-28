using System.Collections.Generic;
using App.Scripts.Infrastructure.Progress.Data;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data;

namespace App.Scripts.Infrastructure.Progress
{
  public interface IProgressService
  {

    TowerSaveData TowerData { get; }
    void Save();
    void Load();
    void UpdateTowerAndSave(IEnumerable<CubeTowerData> towerCubes);
  }
}