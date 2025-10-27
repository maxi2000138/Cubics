using App.Scripts.Libs.BaseView;
using UnityEngine;
using UnityEngine.EventSystems;

namespace App.Scripts.SceneCubics.Features.CubePlace.CubeTower
{
  public class CubeTowerArea : MonoView, IDropHandler
  {
    public void OnDrop(PointerEventData eventData)
    {
      Debug.Log("Dropped to cube tower area");
    }
  }
}