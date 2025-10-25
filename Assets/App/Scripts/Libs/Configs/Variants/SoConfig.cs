using Sirenix.OdinInspector;

namespace App.Scripts.Libs.Configs.Variants
{
  public abstract class SoConfig<T> : SerializedScriptableObject, IConfig
  {
    public abstract T Data { get; }
  }
}