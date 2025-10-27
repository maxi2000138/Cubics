using UnityEngine;

namespace App.Scripts.Infrastructure.GraphicRaycaster
{
  public interface IGraphicRaycaster
  {
    T RaycastParent<T>(Vector2 screenPoint) where T : class;
    T Raycast<T>(Vector2 screenPoint) where T : class;
  }
}