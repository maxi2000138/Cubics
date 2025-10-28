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

      var z = _container.localPosition.z;
      var seq = DOTween.Sequence();

      seq.Append(_container.DOScale(_config.AnticipationScale, _config.AnticipationTime).SetEase(Ease.InQuad));

      var approach = _container.DOLocalMove(new Vector3(to.x, to.y, z), _config.JumpDuration).SetEase(Ease.OutCubic);
      var approachTilt = _container.DORotate(new Vector3(0, 0, _config.RotationOnJumpZ), _config.JumpDuration).SetEase(Ease.OutSine);
      seq.Append(approach);
      seq.Join(approachTilt);

      var sink = _container.DOLocalMoveY(to.y - _config.SinkDepth, _config.SinkTime).SetEase(Ease.InCubic);
      var spin = _container.DORotate(new Vector3(0, 0, _config.RotationOnJumpZ * 4f), _config.SinkTime).SetEase(Ease.InSine);
      var stretch = _container.DOScale(_config.FallStretch, _config.SinkTime * 0.5f).SetEase(Ease.OutSine);
      seq.Append(sink);
      seq.Join(spin);
      seq.Join(stretch);

      return PlaySequenceAsync(seq);
    }

    [Serializable]
    public class Config
    {
      [Header("Anticipation")] 
      public Vector2 AnticipationScale = new Vector2(0.9f, 1.1f);
      public float AnticipationTime = 0.06f;

      [Header("Approach")] 
      public float JumpDuration = 0.3f;
      public float RotationOnJumpZ = 12f;

      [Header("Sink")] 
      public float SinkDepth = 60f;
      public float SinkTime = 0.22f;
      public Vector2 FallStretch = new Vector2(0.92f, 1.08f);
    }
  }
}