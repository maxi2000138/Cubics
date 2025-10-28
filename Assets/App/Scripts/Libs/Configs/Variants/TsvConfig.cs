using System.Collections.Generic;

namespace App.Scripts.Libs.Configs.Variants
{
  public abstract class TsvConfig<TKey, TData> : TsvConfigBase
  {
    public Dictionary<TKey, TData> Data { get; private set; }

    public abstract TData Parse(List<string> row);
    public abstract TKey GetKey(TData data);

    public override void Load(List<List<string>> textData)
    {
      var dictionary = new Dictionary<TKey, TData>();

      foreach (List<string> row in textData)
      {
        var data = Parse(row);
        var key = GetKey(data);
        dictionary.Add(key, data);
      }

      Data = dictionary;
    }
  }

  public abstract class TsvConfigBase : IConfig
  {
    public abstract void Load(List<List<string>> textData);
  }
}