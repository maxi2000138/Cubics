using App.Scripts.Libs.Systems;
using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.CubeDrag.Data;
using App.Scripts.SceneCubics.Features.CubeDrag.Service;
using App.Scripts.SceneCubics.Features.CubeDrag.View;
using App.Scripts.SceneCubics.Features.Factory;
using App.Scripts.SceneCubics.Features.Level;
using R3;

namespace App.Scripts.SceneCubics.Features.CubeDrag.Systems
{
  public class CubeDragSystem : ISystem
  {
    private readonly LevelModel _levelModel;
    private readonly IGameFactory _gameFactory;
    private readonly DragParent _dragParent;
    private readonly ICubeDragService _cubeDragService;

    private CompositeDisposable _disposable;

    public CubeDragSystem(LevelModel levelModel, IGameFactory gameFactory, DragParent dragParent, 
      ICubeDragService cubeDragService)
    {
      _levelModel = levelModel;
      _gameFactory = gameFactory;
      _dragParent = dragParent;
      _cubeDragService = cubeDragService;
    }

    public void Init()
    {
      _disposable = new CompositeDisposable();
      _levelModel.OnCubeDrag.Subscribe(OnDrag).AddTo(_disposable);
    }

    public void Tick(float deltaTime) { }

    public void Cleanup()
    {
      _disposable.Dispose();
    }

    private void OnDrag((CubeUnit cube, DragEvent dragEvent) data)
    {
      if(data.dragEvent.Type == DragEventType.Begin) OnDragBegin(data);
      if(data.dragEvent.Type == DragEventType.Drag) OnDragging(data);
      if(data.dragEvent.Type == DragEventType.End) OnDragEnd(data);
    }
    
    private void OnDragBegin((CubeUnit cube, DragEvent dragEvent) data)
    {
      _levelModel.SetDragCube(data.cube);
      _cubeDragService.MoveCubeToPosition(_levelModel.DragCube.CurrentValue, data.dragEvent.Position);
    }
    
    private void OnDragging((CubeUnit cube, DragEvent dragEvent) data)
    {
      _cubeDragService.MoveCubeToPosition(_levelModel.DragCube.CurrentValue, data.dragEvent.Position);
    }
    
    private void OnDragEnd((CubeUnit cube, DragEvent dragEvent) data)
    {
      _levelModel.SetDragCube(null); 
    }
    
    private void SpawnDragCube(CubeUnit cube)
    {
      var cubeModel = new CubeModel(cube.Model.Color);
      var newCube = _gameFactory.CreateCube(cubeModel, cube.Rect, _dragParent.transform);
      _levelModel.SetDragCube(newCube);
    }
  }
}