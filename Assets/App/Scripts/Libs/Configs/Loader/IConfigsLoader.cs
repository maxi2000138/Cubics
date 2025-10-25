using System.Collections.Generic;
using UnityEngine;

namespace App.Scripts.Libs.Configs.Loader
{
  public interface IConfigsLoader
  {
    T LoadSoConfig<T>() where T : Object, IConfig;
    List<List<string>> LoadTsvConfig<T>() where T : IConfig;
  }
}