using System.Collections.Generic;
using App.Scripts.Libs.Configs.Variants;

namespace App.Scripts.Infrastructure.Localization.Config
{
  public class LocalizationConfig : TsvConfig<string, LocalizationData>
  {
    public override string GetKey(LocalizationData data) => data.Key;
    public override LocalizationData Parse(List<string> row)
    {
      return new LocalizationData
      {
        Key = row[0],
        English = row[1],
      };
    }
  }
}