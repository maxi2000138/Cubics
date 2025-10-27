using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.CubeDrag.Data;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubeDrag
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