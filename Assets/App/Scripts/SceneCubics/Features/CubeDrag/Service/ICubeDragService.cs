using App.Scripts.Libs.ScrollRect;
using App.Scripts.SceneCubics.Features.Cube;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubeDrag.Service
{
  public interface ICubeDragService
  {
    void EnableCubesRaycasts();
    void DisableCubesRaycasts();
    void MoveCubeToPosition(CubeUnit cube, Vector2 position);
    float DragAngle(ScrollDragData dragData, Vector2 currentPos);
    bool CanStartDrag(ScrollDragData dragData, Vector2 currentPos);
    bool IsHorizontalDrag(float dragAngle);
  }
}