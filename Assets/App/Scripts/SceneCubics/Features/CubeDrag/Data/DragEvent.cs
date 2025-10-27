using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubeDrag.Data
{
  public struct DragEvent
  {
    public DragEventType Type;
    public Vector2 Position;
    public DragEvent(Vector2 position, DragEventType type)
    {
      Position = position;
      Type = type;
    }
  }
}