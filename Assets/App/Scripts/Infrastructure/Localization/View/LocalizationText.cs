using TMPro;
using UnityEngine;
using Zenject;

namespace App.Scripts.Infrastructure.Localization.View
{
  public class LocalizationText : MonoBehaviour
  {
    [SerializeField] private TMP_Text _text;
    
    private ILocalizationService _localizationService;
    private string _key;
    
    [Inject]
    public void Construct(ILocalizationService localizationService)
    {
      _localizationService = localizationService;
    }
    
    public void SetLocalizeText(string key)
    {
      _key = key;
      UpdateText(key);
    }
    
    private void UpdateText(string key) => _text.text = _localizationService.LocalizeKey(key);
  }
}