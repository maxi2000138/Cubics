using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace App.Scripts.Infrastructure.GraphicRaycaster
{
  public class GraphicRaycaster : IGraphicRaycaster
  {
    private readonly List<RaycastResult> _results = new List<RaycastResult>();
    
    public T RaycastParent<T>(Vector2 screenPoint) where T : class => Raycast(screenPoint, TargetParentObject<T>);

    public T Raycast<T>(Vector2 screenPoint) where T : class => Raycast(screenPoint, TargetCurrentObject<T>);

    private T Raycast<T>(Vector2 screenPoint, Func<RaycastResult,T> targetObject) where T : class
    {
      PointerEventData pointerData = new PointerEventData(EventSystem.current) 
        { position = screenPoint, };
      
      _results.Clear();
      EventSystem.current.RaycastAll(pointerData, _results);
        
      foreach (RaycastResult result in _results)
      {
        var target = targetObject(result);
        if (target != null)
        {
          return target;
        }
      }
      
      return null;
    }
    
    private T TargetParentObject<T>(RaycastResult result) where T : class => result.gameObject.GetComponentInParent<T>();
    private T TargetCurrentObject<T>(RaycastResult result) where T : class => result.gameObject.GetComponent<T>();
  }
}