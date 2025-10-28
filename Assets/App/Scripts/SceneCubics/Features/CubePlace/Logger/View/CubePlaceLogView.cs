using App.Scripts.Infrastructure.Localization.View;
using App.Scripts.Libs.BaseView;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubePlace.Logger.View
{
  public class CubePlaceLogView : MonoView
  {
    [SerializeField] private LocalizationText _text;
    [SerializeField] private CubePlaceLogAnimator _animator;

    public void DisplayText(string textKey) 
    {
      _text.SetLocalizeText(textKey);
      _animator.AnimateAppear();
    }
  }
}