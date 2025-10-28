using System;
using App.Scripts.Libs.BaseView;
using App.Scripts.SceneCubics.Features.Cube.View.Animator;
using App.Scripts.SceneCubics.Features.CubeDrag;
using App.Scripts.SceneCubics.Features.CubeDrag.Data;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace App.Scripts.SceneCubics.Features.Cube.View
{
  public class CubeView : MonoView, IBeginDragHandler, IDragHandler, IEndDragHandler
  {
    [SerializeField] private Image _viewCube;
    [SerializeField] private AnimatorCubeView _animator;
    
    private readonly Subject<DragEvent> _onDrag = new();

    public Observable<DragEvent> OnDragging => _onDrag;
    
    public void OnBeginDrag(PointerEventData e) => _onDrag.OnNext(new DragEvent(e.position, DragEventType.Begin));
    public void OnDrag(PointerEventData e) => _onDrag.OnNext(new DragEvent(e.position, DragEventType.Drag));
    public void OnEndDrag(PointerEventData e) => _onDrag.OnNext(new DragEvent(e.position, DragEventType.End));
    
    public CubeModel Model { get; private set; }
    public Rect Rect { get; private set; }
    
    public void SetSprite(Sprite s) => _viewCube.sprite = s;
    
    public void SetModel(CubeModel model)
    {
      Model = model;
    }

    public void Apply(Rect rect) 
    {
      Rect = rect;
    }
    
    public void MoveTo(Vector2 to) => rectTransform.localPosition = to;
    public UniTask ClimbOnTower(Vector2 to) => _animator.AnimateClimbOnTower(to);
    public UniTask JumpIntoHole(Vector2 to) => _animator.AnimateHoleJump(to);
    public UniTask Disappear() => _animator.AnimateDisappear();
    public UniTask FallDownTo(Vector2 to) => _animator.AnimateFallDown(to);

    private void OnDestroy() 
    {
      _onDrag.Dispose(); 
    }
  }
}
