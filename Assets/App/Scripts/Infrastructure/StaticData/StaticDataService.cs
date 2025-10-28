using App.Scripts.Infrastructure.Localization.Config;
using App.Scripts.Libs.Configs.Loader;
using App.Scripts.SceneCubics.Features.Cube.Config;
using App.Scripts.SceneCubics.Features.Level.Config;

namespace App.Scripts.Infrastructure.StaticData
{
  public class StaticDataService : IStaticDataService
  {
    private readonly IConfigsLoader _configsLoader;
    
    public CubesInfoConfig CubesInfo {get; private set;}
    public LevelInfoConfig LevelInfo { get; private set; }
    public LocalizationConfig LocalizationConfig { get; private set; }

    public StaticDataService(IConfigsLoader configsLoader)
    {
      _configsLoader = configsLoader;
    }

    public void LoadAll()
    {
      CubesInfo = _configsLoader.LoadSoConfig<CubesInfoConfig>();
      LevelInfo = _configsLoader.LoadSoConfig<LevelInfoConfig>();
      LocalizationConfig = _configsLoader.LoadTsvConfig<LocalizationConfig>();
    }
  }
}