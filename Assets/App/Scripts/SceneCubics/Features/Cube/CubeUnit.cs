using App.Scripts.SceneCubics.Features.Cube.View;
using App.Scripts.SceneCubics.Features.CubeDrag;
using App.Scripts.SceneCubics.Features.CubeDrag.Data;
using R3;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Cube
{
  public class CubeUnit
  {
    private readonly Subject<DragEvent> _onDrag = new();
    
    private CompositeDisposable _viewDisposable;
    
    public CompositeDisposable UnitDisposable { get; }
    public CubeModel Model { get; }
    public CubeView View { get; private set; }
    public Rect Rect { get; set; }
    
    public Observable<DragEvent> OnDrag => _onDrag;

    public CubeUnit(CubeModel cubeModel, Rect rect)
    {
      Model = cubeModel;
      Rect = rect;
      UnitDisposable = new CompositeDisposable();
    }
    
    public void Remove() 
    {
      UnbindView();
      View?.Remove();
      
      _onDrag.Dispose(); 
    }
    
    public void UpdatePosition(Vector2 position) 
    {
      Rect = new Rect(position, Rect.size);
      View.Apply(Rect);
    }
    
    public void UpdateView(CubeView cubeView)
    {
      UnbindView();
      View = cubeView;
      BindView(cubeView);
      
      View.SetModel(Model);
      View.Apply(Rect);
      View.MoveTo(Rect.position);
    }
    
    private void BindView(CubeView view) 
    {
      _viewDisposable = new CompositeDisposable();
      view.OnDragging.Subscribe(_onDrag.OnNext).AddTo(_viewDisposable);
    }

    private void UnbindView() 
    {
      _viewDisposable?.Dispose();
      _viewDisposable = null;
    }
  }
}