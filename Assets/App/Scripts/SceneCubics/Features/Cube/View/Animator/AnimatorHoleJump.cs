using System;
using Cysharp.Threading.Tasks;
using App.Scripts.Infrastructure.Animator;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Cube.View.Animator
{
  public class AnimatorHoleJump : BaseAnimatorTween
  {
    [SerializeField] private Transform _container;
    [SerializeField] private Config _config;

    public UniTask AnimateAsync(Vector2 to)
    {
      CancelAnimation();

      var seq = DOTween.Sequence();
      seq.Append(_container.DOScale(_config.AnticipationScale, _config.AnticipationTime).SetEase(Ease.InQuad));

      var jump = _container.DOLocalJump(new Vector3(to.x, to.y, _container.localPosition.z), _config.JumpPower, 1, _config.JumpDuration).SetEase(Ease.OutCubic);
      TweenerCore<Quaternion, Vector3, QuaternionOptions> rotate = _container.DORotate(new Vector3(0, 0, _config.RotationOnJumpZ), _config.JumpDuration).SetEase(Ease.OutQuad);
      seq.Append(jump);
      seq.Join(rotate);

      seq.Append(_container.DOScale(Vector3.zero, _config.ShrinkTime).SetEase(Ease.InBack));

      return PlaySequenceAsync(seq);
    }

    [Serializable]
    public class Config
    {
      [Header("Anticipation")] public Vector2 AnticipationScale = new Vector2(0.9f, 1.1f);
      public float AnticipationTime = 0.06f;

      [Header("Jump")] public float JumpDuration = 0.35f;
      public float JumpPower = 0.1f;
      public float RotationOnJumpZ = 15f;

      [Header("Disappear")] public float ShrinkTime = 0.15f;
    }
  }
}