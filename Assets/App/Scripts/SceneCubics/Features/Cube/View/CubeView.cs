using App.Scripts.Libs.BaseView;
using App.Scripts.SceneCubics.Features.Cube.View.Animator;
using UnityEngine;
using UnityEngine.UI;

namespace App.Scripts.SceneCubics.Features.Cube.View
{
  public class CubeView : MonoView
  {
    [SerializeField] private Image _viewCube;
    [SerializeField] private AnimatorCubeView _animator;
    
    public void SetSprite(Sprite sprite)
    {
      _viewCube.sprite = sprite;
    }
  }
}