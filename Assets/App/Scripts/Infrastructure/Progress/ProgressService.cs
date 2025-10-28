using System.Collections.Generic;
using App.Scripts.Infrastructure.SaveLoad;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data;

namespace App.Scripts.Infrastructure.Progress
{
    public sealed class ProgressService : IProgressService
    {
        private readonly ISaveLoadService _saveLoadService;

        public TowerSaveData TowerData { get; private set; }
        
        public ProgressService(ISaveLoadService saveLoadService)
        {
            _saveLoadService = saveLoadService;
        }
        
        public void Save()
        {
            _saveLoadService.Save(TowerData, DataKeys.Tower);
        }
        
        public void Load()
        {
            TowerData = _saveLoadService.Load<TowerSaveData>(DataKeys.Tower) ?? new TowerSaveData();
        }
        
        public void UpdateTowerAndSave(IEnumerable<CubeTowerData> towerCubes)
        {
            TowerData.Entries.Clear();
            if (towerCubes is ICollection<CubeTowerData> col)
                TowerData.Entries.Capacity = col.Count;

            foreach (var t in towerCubes)
            {
                TowerData.Entries.Add(new TowerSaveEntry(
                    t.Cube.Model.Color,
                    t.Position.x,
                    t.Position.y));
            }

            Save();
        }
    }
}