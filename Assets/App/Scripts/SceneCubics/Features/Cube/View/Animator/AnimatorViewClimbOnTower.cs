  using System;
using Cysharp.Threading.Tasks;
using App.Scripts.Infrastructure.Animator;
using DG.Tweening;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Cube.View.Animator
{
  public class AnimatorViewClimbOnTower : BaseAnimatorTween
  {
    [SerializeField] private Transform _container;
    [SerializeField] private AnimatorConfig _animatorConfig;
    
    public UniTask AnimateClimbAsync(Vector2 to)
    {
      CancelAnimation();

      var initialScale = _container.localScale;

      var seq = DOTween.Sequence();
      var anticScale = new Vector3(
        initialScale.x * _animatorConfig.AnticipationScale.x,
        initialScale.y * _animatorConfig.AnticipationScale.y,
        initialScale.z
      );
      seq.Append(_container.DOScale(anticScale, _animatorConfig.AnticipationTime).SetEase(Ease.InQuad));

      var jump = _container
        .DOLocalJump(new Vector3(to.x, to.y, _container.localPosition.z), _animatorConfig.JumpPower, 1, _animatorConfig.JumpDuration)
        .SetEase(Ease.OutCubic);
      seq.Append(jump);

      var landPunch = ComputePunchAmplitude(initialScale, _animatorConfig.LandPunch);
      seq.Append(_container.DOPunchScale(landPunch, _animatorConfig.LandPunchTime, _animatorConfig.LandPunchVibrato, _animatorConfig.LandPunchElasticity));
      seq.Append(_container.DOScale(initialScale, _animatorConfig.SettleTime).SetEase(Ease.OutSine));

      return PlaySequenceAsync(seq);
    }
    
    [Serializable]
    public class AnimatorConfig
    {
      [Header("Anticipation (multipliers)")] public Vector2 AnticipationScale = new Vector2(0.95f, 1.05f);
      public float AnticipationTime = 0.08f;
      
      [Header("Jump")] public float JumpDuration = 0.45f;
      public float JumpPower = 0.12f;
      
      [Header("Landing (amplitude as fraction or factor)")]
      public Vector2 LandPunch = new Vector2(0.06f, -0.04f);
      public float LandPunchTime = 0.12f;
      public int LandPunchVibrato = 6;
      public float LandPunchElasticity = 0.5f;
      
      [Header("Settle")]
      public float SettleTime = 0.06f;
    }
    private static Vector3 ComputePunchAmplitude(Vector3 baseScale, Vector2 cfg)
    {
      float ToDelta(float v, float baseS)
      {
        if (Mathf.Abs(v) > 0.5f) return (v - 1f) * baseS;
        return v * baseS;
      }
      return new Vector3(
        ToDelta(cfg.x, baseScale.x),
        ToDelta(cfg.y, baseScale.y),
        0f
      );
    }
  }
}
