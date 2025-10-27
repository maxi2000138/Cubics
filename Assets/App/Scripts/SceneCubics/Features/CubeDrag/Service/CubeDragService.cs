using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.CubeDrag.Data;
using App.Scripts.SceneCubics.Features.CubeDrag.View;
using App.Scripts.SceneCubics.Features.CubeScroll;
using App.Scripts.Utils;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubeDrag
{
  public class CubeDragService : ICubeDragService
  {
    private const float MIN_DRAG_DISTANCE = 10f;
    private const float HORIZONTAL_ANGLE_THRESHOLD = 5f;

    private readonly ViewCamera.ViewCamera _viewCamera;
    private readonly DragParent _dragParent;
    private readonly CubeScrollView _cubeScrollView;

    public CubeDragService(ViewCamera.ViewCamera viewCamera, DragParent dragParent, CubeScrollView cubeScrollView)
    {
      _viewCamera = viewCamera;
      _dragParent = dragParent;
      _cubeScrollView = cubeScrollView;
    }
    
    public void EnableCubesRaycasts() => _cubeScrollView.CubesRaycastBlockerSetActive(true);
    public void DisableCubesRaycasts() => _cubeScrollView.CubesRaycastBlockerSetActive(false);

    public float DragAngle(ScrollDragData dragData, Vector2 currentPos)
    {
      var delta = Delta(dragData, currentPos);
      
      float angleRad = Mathf.Atan2(delta.y, delta.x);
      float angleDeg = Mathf.Abs(angleRad * Mathf.Rad2Deg);
      
      return angleDeg;
    }
    
    public bool CanStartDrag(ScrollDragData dragData, Vector2 currentPos)
    {
      if (dragData is { IsDragging: true })
        return false;

      return Delta(dragData, currentPos).magnitude >= MIN_DRAG_DISTANCE;
    }

    public bool IsHorizontalDrag(float dragAngle)
    {
      return dragAngle is <= HORIZONTAL_ANGLE_THRESHOLD or >= 180f - HORIZONTAL_ANGLE_THRESHOLD;
    }

    public void MoveCubeToPosition(CubeUnit cube, Vector2 screenPos)
    {
      if (_viewCamera.ScreenPointToLocalPointInRectangle(_dragParent.rectTransform, screenPos, out var localPosition))
      {
        cube.MoveTo(localPosition.AddY(cube.Rect.height));
      }
    }
    
    private static Vector2 Delta(ScrollDragData dragData, Vector2 currentPos)
    {
      var delta = currentPos - dragData.StartDragPosition;
      return delta;
    }
  }
}