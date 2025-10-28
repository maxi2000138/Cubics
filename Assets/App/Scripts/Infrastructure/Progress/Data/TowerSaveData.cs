using System.Collections.Generic;
using App.Scripts.SceneCubics.Features.Cube.Data;
using Newtonsoft.Json;

namespace App.Scripts.Infrastructure.Progress.Data
{
  [JsonObject]
  public class TowerSaveData
  {
    [JsonProperty] public List<TowerSaveEntry> Entries;

    public TowerSaveData()
    {
      Entries = new List<TowerSaveEntry>();
    }
  }

  [JsonObject]
  public struct TowerSaveEntry
  {
    [JsonProperty] public CubeColor Color;
    [JsonProperty] public float x;
    [JsonProperty] public float y;

    public TowerSaveEntry(CubeColor color, float x, float y)
    {
      Color = color;
      this.x = x;
      this.y = y;
    }
  }
}