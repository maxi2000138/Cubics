using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Cube.View.Animator
{
  public class AnimatorCubeView : MonoBehaviour
  {
    [SerializeField] private AnimatorViewClimbOnTower _animatorCubeJumpOnTower;
    [SerializeField] private AnimatorHoleJump _animatorHoleJump;
    [SerializeField] private AnimatorCubeDissapear _animatorCubeDissapear;
    [SerializeField] private AnimatorCubeFallDown _animatorCubeFallDown;
    
    public UniTask AnimateClimbOnTower(Vector2 to) =>
      _animatorCubeJumpOnTower != null ? _animatorCubeJumpOnTower.AnimateClimbAsync(to) : UniTask.CompletedTask;

    public UniTask AnimateHoleJump(Vector2 to) =>
      _animatorHoleJump != null ? _animatorHoleJump.AnimateAsync(to) : UniTask.CompletedTask;

    public UniTask AnimateDisappear() =>
      _animatorCubeDissapear != null ? _animatorCubeDissapear.AnimateAsync() : UniTask.CompletedTask;

    public UniTask AnimateFallDown(Vector2 to) =>
      _animatorCubeFallDown != null ? _animatorCubeFallDown.AnimateAsync(to) : UniTask.CompletedTask;
  }
}
