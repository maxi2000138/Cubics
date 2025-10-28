using System;
using UnityEngine;

namespace App.Scripts.Infrastructure.SaveLoad
{
    public class PlayerPrefsSaveLoadService : ISaveLoadService
    {
        public void Save<T>(T data, string key)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            var json = data.ToSerialize();
            PlayerPrefs.SetString(key, json);
            PlayerPrefs.Save();
        }
        
        public T Load<T>(string key)
        {
            if (!PlayerPrefs.HasKey(key))
                return default;

            var json = PlayerPrefs.GetString(key);
            if (string.IsNullOrEmpty(json))
                return default;

            return json.ToDeserialize<T>();
        }
    }
}
