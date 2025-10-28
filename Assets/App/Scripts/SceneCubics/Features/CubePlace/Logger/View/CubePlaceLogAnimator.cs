using System;
using App.Scripts.Infrastructure.Animator;
using DG.Tweening;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubePlace.Logger.View
{
  public class CubePlaceLogAnimator : BaseAnimatorTween
  {
    [SerializeField] private CanvasGroup _fadeCanvas;
    [SerializeField] private AnimatorConfig _animatorConfig;

    public void AnimateAppear()
    {
      CancelAnimation();

      var animationAppear = DOTween.Sequence()
        .Append(_fadeCanvas.DOFade(1, _animatorConfig.ShowTime))
        .AppendInterval(_animatorConfig.ShowTime)
        .Append(_fadeCanvas.DOFade(0, _animatorConfig.FadeTime))
        .Play();
      
      PlaySequenceAsync(animationAppear);
    }
    
    [Serializable]
    public class AnimatorConfig
    {
      public float ShowTime = 1f;
      public float FadeTime = 2f;
    }
  }
}