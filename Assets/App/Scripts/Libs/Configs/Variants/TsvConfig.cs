using System.Collections.Generic;

namespace App.Scripts.Libs.Configs.Variants
{
  public abstract class TsvConfig<T> : IConfig
  {
    public abstract T Parse(List<List<string>> data);
  }
}