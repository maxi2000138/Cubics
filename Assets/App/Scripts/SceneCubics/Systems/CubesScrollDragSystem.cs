using System.Collections.Generic;
using App.Scripts.Libs.Systems;
using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.Cube.Data;
using App.Scripts.SceneCubics.Features.Cube.View;
using App.Scripts.SceneCubics.Features.CubeDrag;
using App.Scripts.SceneCubics.Features.CubeDrag.Data;
using App.Scripts.SceneCubics.Features.CubeDrag.View;
using App.Scripts.SceneCubics.Features.CubeScroll;
using App.Scripts.SceneCubics.Features.Factory;
using App.Scripts.SceneCubics.Features.Level;
using R3;
using UnityEngine;
using UnityEngine.EventSystems;

namespace App.Scripts.SceneCubics.Systems
{
  public class CubesScrollDragSystem : ISystem
  {
    private readonly LevelModel _levelModel;
    private readonly ICubeDragService _cubeDragService;
    private readonly CubeScrollView _cubeScrollView;
    private readonly IGameFactory _gameFactory;
    private readonly DragParent _dragParent;
    
    private CompositeDisposable _disposable;
    private ScrollDragData ScrollData => _cubeScrollView.ScrollRect.ScrollData;
    private CubeUnit DragCube => _levelModel.DragCube.CurrentValue;
    
    public CubesScrollDragSystem(LevelModel levelModel, ICubeDragService cubeDragService, 
      CubeScrollView cubeScrollView, IGameFactory gameFactory, DragParent dragParent)
    {
      _levelModel = levelModel;
      _cubeDragService = cubeDragService;
      _cubeScrollView = cubeScrollView;
      _gameFactory = gameFactory;
      _dragParent = dragParent;
    }
    
    public void Init()
    {
      _disposable = new CompositeDisposable();
      _levelModel.OnCubeScrollViewDrag.Subscribe(OnDrag).AddTo(_disposable);
      
      _cubeScrollView.ScrollRect.SetScrollDragActive(false);
    }
    
    public void Tick(float deltaTime) { }
    
    public void Cleanup()
    {
      _disposable.Dispose();
    }

    private void OnDrag((CubeScrollView scrollView, DragEvent dragEvent) data)
    {
      if (data.dragEvent.Type == DragEventType.Begin) OnDragBegin(data);
      if (data.dragEvent.Type == DragEventType.Drag) OnDragging(data);
      if (data.dragEvent.Type == DragEventType.End) OnDragEnd(data);
    }
    
    private void OnDragBegin((CubeScrollView scrollView, DragEvent dragEvent) data)
    {
      _cubeScrollView.ClearScrollData();
      _cubeScrollView.ScrollRect.ScrollData.StartDragPosition = data.dragEvent.Position;
    }

    private void OnDragging((CubeScrollView scrollView, DragEvent dragEvent) data)
    {
      if(ScrollData.IsDragging == false && _cubeDragService.CanStartDrag(ScrollData, data.dragEvent.Position))
      {
        ScrollData.IsDragging = true;
        
        var dragAngle = _cubeDragService.DragAngle(ScrollData, data.dragEvent.Position);
        if (_cubeDragService.IsHorizontalDrag(dragAngle) == false && TryGetCubeAtPosition(ScrollData.StartDragPosition, out CubeView cubeView))
        {
          var cube = SpawnCubeByView(cubeView);
          _levelModel.SetDragCube(cube); 
          _cubeScrollView.ScrollRect.SetScrollDragActive(false);
        }
        else
        {
          _cubeScrollView.ScrollRect.SetScrollDragActive(true);
        }
      }
      
      if (ScrollData.IsDragging)
      {
        DragCube?.View.OnDrag(PointerData(data.dragEvent.Position));
      }
    }

    private void OnDragEnd((CubeScrollView scrollView, DragEvent dragEvent) data)
    {
      DragCube?.View.OnEndDrag(PointerData(data.dragEvent.Position));
      
      _cubeDragService.DisableCubesRaycasts();
      _cubeScrollView.ScrollRect.SetScrollDragActive(false);
    }

    private bool TryGetCubeAtPosition(Vector2 position, out CubeView targetCubeView)
    {
      PointerEventData pointerData = PointerData(position);
      
      _cubeDragService.EnableCubesRaycasts();
      List<RaycastResult> results = new List<RaycastResult>();
      EventSystem.current.RaycastAll(pointerData, results);
        
      targetCubeView = null;
      foreach (RaycastResult result in results)
      {
        var cubeView = result.gameObject.GetComponentInParent<CubeView>();
        if (cubeView != null)
        {
          targetCubeView = cubeView;
          return true;
        }
      }
      
      return false;
    }
    
    private CubeUnit SpawnCubeByView(CubeView cube)
    {
      Rect rect = new Rect(cube.Rect);
      var newCubeModel = new CubeModel(cube.Model.Color);
      var newCube = _gameFactory.CreateCube(newCubeModel, rect, _dragParent.transform);
      return newCube;
    }
    
    private PointerEventData PointerData(Vector2 position) => new PointerEventData(EventSystem.current) { position = position, };
  }
}
