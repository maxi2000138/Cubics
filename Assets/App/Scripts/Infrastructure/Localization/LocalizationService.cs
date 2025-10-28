using System.Collections.Generic;
using App.Scripts.Infrastructure.Localization.Config;
using App.Scripts.Infrastructure.StaticData;
using App.Scripts.Libs.Utils;
using UnityEngine;

namespace App.Scripts.Infrastructure.Localization
{
    public class LocalizationService : ILocalizationService
    {
        private readonly IStaticDataService _staticData;
    
        private LocalizationConfig Config => _staticData.LocalizationConfig;

        public LocalizationService(IStaticDataService staticData)
        {
            _staticData = staticData;
        }
    
        public string LocalizeKey(string key)
        {
            if (!IsLocalizationKey(key))
                return key;
        
            if (TryGetLocalization(key, out var entry) == false)
            {
                Debug.LogError($"Has no localization for key '{key}'. Key missed or localization is empty");
                return key.WithColorTag(Color.magenta);
            }
        
            return entry;
        }

        private bool TryGetLocalization(string key, out string entry)
        {
            entry = null;

            var locData = Config.Data.GetValueOrDefault(key);
            if (locData == null)
                return false;

            entry = GetCurrentLocalization(locData);
            return !entry.IsNullOrEmpty();
        }
    
        private bool IsLocalizationKey(string key) => !key.IsNullOrEmpty() && key[0] == '#';
        private string GetCurrentLocalization(LocalizationData data) => data.English;
    }
}