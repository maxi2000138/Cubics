using System;
using System.Collections.Generic;
using App.Scripts.Utils;
using UnityEngine;
using Object = UnityEngine.Object;

namespace App.Scripts.Libs.Configs.Loader
{
  public class ConfigsLoader : IConfigsLoader
  {
    private const string SoFolder = "Configs/So/";
    private const string TsvFolder = "Configs/Tsv/";

    public T LoadSoConfig<T>() where T : Object, IConfig
    {
      var config = Resources.Load<T>(SoFolder + typeof(T).Name);
      
      if (config == null)
        throw new Exception($"Can't load config at '{SoFolder}{typeof(T).Name}'");
      
      return config;
    }
    
    public List<List<string>> LoadTsvConfig<T>() where T : IConfig
    {
      var textAsset = Resources.Load<TextAsset>(TsvFolder + ConfigName<T>());
      if (textAsset == null)
        throw new Exception($"Can't load config at '{TsvFolder}{ConfigName<T>()}'");
            
      var data = TsvHelper.ParseTsv(textAsset.text);
      Resources.UnloadAsset(textAsset);
            
      data.RemoveAt(0);
      return data;
    }
    
    private string ConfigName<T>() where T : IConfig => typeof(T).Name;
  }
}