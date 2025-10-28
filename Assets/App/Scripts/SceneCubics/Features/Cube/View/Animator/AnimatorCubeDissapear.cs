using System;
using Cysharp.Threading.Tasks;
using App.Scripts.Infrastructure.Animator;
using DG.Tweening;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Cube.View.Animator
{
  public class AnimatorCubeDissapear : BaseAnimatorTween
  {
    [SerializeField] private Transform _container;
    [SerializeField] private Config _config;

    public UniTask AnimateAsync()
    {
      CancelAnimation();

      var seq = DOTween.Sequence();
      seq.Append(_container.DOPunchScale(_config.Punch, _config.PunchTime, _config.PunchVibrato, _config.PunchElasticity));
      seq.Append(_container.DOScale(Vector3.zero, _config.ShrinkTime).SetEase(Ease.InBack));

      return PlaySequenceAsync(seq);
    }

    [Serializable]
    public class Config
    {
      [Header("Punch")] 
      public Vector2 Punch = new Vector2(1.1f, 0.9f);
      public float PunchTime = 0.1f;
      public int PunchVibrato = 6;
      public float PunchElasticity = 0.6f;

      [Header("Disappear")] 
      public float ShrinkTime = 0.15f;
    }
  }
}