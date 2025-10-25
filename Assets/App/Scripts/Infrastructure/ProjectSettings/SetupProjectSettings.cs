using App.Scripts.Infrastructure.ProjectSettings.Config;
using UnityEngine;
using Zenject;

namespace App.Scripts.Infrastructure.ProjectSettings
{
  public class SetupProjectSettings : IInitializable
  {
    private readonly ConfigProjectSettings _configProjectSettings;
    public SetupProjectSettings(ConfigProjectSettings configProjectSettings)
    {
      _configProjectSettings = configProjectSettings;
    }
    
    public void Initialize()
    { 
      Application.targetFrameRate = _configProjectSettings.TargetFps;
    }
  }
}