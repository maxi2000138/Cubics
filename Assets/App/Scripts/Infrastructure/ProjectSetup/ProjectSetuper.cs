using App.Scripts.Infrastructure.ProjectSettings.Config;
using App.Scripts.Infrastructure.StaticData;
using UnityEngine;
using Zenject;

namespace App.Scripts.Infrastructure.ProjectSetup
{
  public class ProjectSetuper : IInitializable
  {
    private readonly ConfigProjectSettings _configProjectSettings;
    private readonly IStaticDataService _staticDataService;
    
    public ProjectSetuper(ConfigProjectSettings configProjectSettings, IStaticDataService staticDataService)
    {
      _configProjectSettings = configProjectSettings;
      _staticDataService = staticDataService;
    }
    
    public void Initialize()
    {
      SetupFrameRate();

      LoadStaticData();
    }
    private void LoadStaticData() => _staticDataService.LoadAll();
    private void SetupFrameRate() => Application.targetFrameRate = _configProjectSettings.TargetFps;
  }
}