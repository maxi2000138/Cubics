using App.Scripts.Libs.Configs.Variants;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Cube.Config
{
  [CreateAssetMenu(fileName = nameof(CubesInfoConfig), menuName = "Configs/" + nameof(CubesInfoConfig), order = 0)]
  public class CubesInfoConfig : SoConfig<CubesInfo>
  {
    [SerializeField] private CubesInfo _data;

    public override CubesInfo Data => _data;
  }
}