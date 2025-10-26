using App.Scripts.Libs.Configs.Variants;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.LevelInfo.Config
{
  [CreateAssetMenu(fileName = nameof(LevelInfoConfig), menuName = "Configs/" + nameof(LevelInfoConfig), order = 0)]
  public class LevelInfoConfig : SoConfig<LevelInfo>
  {
    [SerializeField] private LevelInfo _levelInfo;
    
    public override LevelInfo Data => _levelInfo;
  }
}