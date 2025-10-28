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

      var z = _container.localPosition.z;
      var from = (Vector2)_container.localPosition;
      var dist = Vector2.Distance(from, to);
      var duration = Mathf.Clamp(dist * _animatorConfig.DurationPerPixel, _animatorConfig.MinDuration, _animatorConfig.MaxDuration);
      var initialScale = _container.localScale;

      var arc = Mathf.Max(10f, dist * _animatorConfig.ArcHeightFactor);
      var p0 = new Vector3(from.x, from.y, z);
      var p1 = new Vector3(Mathf.Lerp(from.x, to.x, 0.35f), Mathf.Lerp(from.y, to.y, 0.35f) + arc, z);
      var p2 = new Vector3(Mathf.Lerp(from.x, to.x, 0.7f), Mathf.Lerp(from.y, to.y, 0.7f) + arc * 0.8f, z);
      var p3 = new Vector3(to.x, to.y, z);

      var seq = DOTween.Sequence();
      var path = _container.DOLocalPath(new[] { p0, p1, p2, p3 }, duration, PathType.CatmullRom).SetEase(Ease.OutCubic);
      seq.Insert(0f, path);

      var takeoff = new Vector3(initialScale.x * _animatorConfig.StretchTakeoff.x, initialScale.y * _animatorConfig.StretchTakeoff.y, initialScale.z);
      var air = new Vector3(initialScale.x * _animatorConfig.StretchAir.x, initialScale.y * _animatorConfig.StretchAir.y, initialScale.z);
      var land = new Vector3(initialScale.x * _animatorConfig.SquashLand.x, initialScale.y * _animatorConfig.SquashLand.y, initialScale.z);

      seq.Insert(0f, _container.DOScale(takeoff, _animatorConfig.SquashTime).SetEase(Ease.InQuad));
      seq.Insert(duration * 0.4f, _container.DOScale(air, _animatorConfig.SquashTime).SetEase(Ease.OutSine));
      seq.Insert(duration, _container.DOScale(land, _animatorConfig.SquashTime).SetEase(Ease.OutQuad));

      seq.Insert(duration, _container.DOLocalMove(new Vector3(to.x, to.y + _animatorConfig.OvershootY, z), _animatorConfig.OvershootTime * 0.5f).SetEase(Ease.OutQuad));
      seq.Append(_container.DOLocalMove(new Vector3(to.x, to.y, z), _animatorConfig.OvershootTime * 0.5f).SetEase(Ease.InQuad));

      seq.Append(_container.DOScale(initialScale, _animatorConfig.SettleTime).SetEase(Ease.OutSine));

      return PlaySequenceAsync(seq);
    }
    
    [Serializable]
    public class AnimatorConfig
    {
      public float DurationPerPixel = 0.0018f;
      public float MinDuration = 0.18f;
      public float MaxDuration = 0.55f;
      public float ArcHeightFactor = 0.35f;
      public float OvershootY = 8f;
      public float OvershootTime = 0.08f;
      public Vector2 StretchTakeoff = new Vector2(1.04f, 0.96f);
      public Vector2 StretchAir = new Vector2(1.02f, 0.98f);
      public Vector2 SquashLand = new Vector2(0.97f, 1.03f);
      public float SquashTime = 0.08f;
      public float SettleTime = 0.06f;
    }
  }
}