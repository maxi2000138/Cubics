using System;
using Cysharp.Threading.Tasks;
using App.Scripts.Infrastructure.Animator;
using DG.Tweening;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Cube.View.Animator
{
  public class AnimatorCubeFallDown : BaseAnimatorTween
  {
    [SerializeField] private Transform _container;
    [SerializeField] private Config _config;

    public UniTask AnimateAsync(Vector2 to)
    {
      CancelAnimation();

      var initialScale = _container.localScale;
      var from = (Vector2)_container.localPosition;
      var dist = Vector2.Distance(from, to);
      var duration = Mathf.Clamp(dist * _config.DurationPerPixel, _config.MinDuration, _config.MaxDuration);

      var seq = DOTween.Sequence();
      seq.Append(_container.DOLocalMove(new Vector3(to.x, to.y, _container.localPosition.z), duration)
        .SetEase(Ease.InQuad));

      var punch = new Vector3(initialScale.x * _config.LandPunch.x - initialScale.x,
        initialScale.y * _config.LandPunch.y - initialScale.y, 0f);
      seq.Append(_container.DOPunchScale(punch, _config.LandPunchTime, _config.LandPunchVibrato, _config.LandPunchElasticity));
      seq.Append(_container.DOScale(initialScale, _config.SettleTime));

      return PlaySequenceAsync(seq);
    }

    [Serializable]
    public class Config
    {
      [Header("Timing")] 
      public float DurationPerPixel = 0.0025f;
      public float MinDuration = 0.08f;
      public float MaxDuration = 0.35f;

      [Header("Landing")]
      public Vector2 LandPunch = new Vector2(1.05f, 0.94f);
      public float LandPunchTime = 0.1f;
      public int LandPunchVibrato = 6;
      public float LandPunchElasticity = 0.5f;
      public float SettleTime = 0.06f;
    }
  }
}