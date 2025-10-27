using System;
using System.Collections.Generic;
using App.Scripts.Libs.ScrollRect;
using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.CubeDrag;
using App.Scripts.SceneCubics.Features.CubeDrag.Data;
using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace App.Scripts.SceneCubics.Features.CubeScroll
{
  public class CubeScrollView : MonoBehaviour
  {
    [SerializeField] private Transform _cubeParent;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private CustomScrollRect _scrollRect;
    
    private List<CubeUnit> _cubes = new List<CubeUnit>();
    
    public CompositeDisposable Disposable = new CompositeDisposable();
    public Observable<DragEvent> OnDrag => _scrollRect.OnDragging;

    public CustomScrollRect ScrollRect => _scrollRect;
    

    public void AddCube(CubeUnit cubeUnit)
    {
      cubeUnit.View.SetParent(_cubeParent);
      
      _cubes.Add(cubeUnit);
    }
    
    public void RemoveCube(CubeUnit cubeUnit)
    {
      cubeUnit.View.SetParent(null);
      
      _cubes.Remove(cubeUnit);
    }
    
    public void ClearScrollData() => _scrollRect.ScrollData = new ScrollDragData();
    public void CubesRaycastBlockerSetActive(bool isblock) => _canvasGroup.blocksRaycasts = isblock;


    private void OnDestroy()
    {
      Disposable.Dispose();
    }
  }
}
