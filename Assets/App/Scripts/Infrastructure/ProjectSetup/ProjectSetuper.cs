using App.Scripts.Infrastructure.Progress;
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
    private readonly IProgressService _progressService;

    public ProjectSetuper(ConfigProjectSettings configProjectSettings, IStaticDataService staticDataService,
      IProgressService progressService)
    {
      _configProjectSettings = configProjectSettings;
      _staticDataService = staticDataService;
      _progressService = progressService;
    }
    
    public void Initialize()
    {
      SetupFrameRate();

      LoadStaticData();
      LoadProgress();
    }
    
    private void SetupFrameRate() => Application.targetFrameRate = _configProjectSettings.TargetFps;
    private void LoadStaticData() => _staticDataService.LoadAll();
    private void LoadProgress() => _progressService.Load();
  }
}