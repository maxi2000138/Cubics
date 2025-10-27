using UnityEngine;

namespace App.Scripts.SceneCubics.Features.ViewCamera
{
  public class ViewCamera : MonoBehaviour
  {
    [SerializeField] private Camera _gameCamera;

    public bool ScreenPointToLocalPointInRectangle(RectTransform parent, Vector2 screenPos, out Vector2 localPosition) => 
      RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPos, _gameCamera, out localPosition);
    public Vector3 ScreenToWorldPoint(Vector2 scrollDataStartDragPosition) => _gameCamera.ScreenToWorldPoint(scrollDataStartDragPosition);
  }
}