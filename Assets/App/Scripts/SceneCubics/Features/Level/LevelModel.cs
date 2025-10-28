using System.Collections.Generic;
using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.CubeDrag;
using App.Scripts.SceneCubics.Features.CubeDrag.Data;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data;
using App.Scripts.SceneCubics.Features.CubeScroll;
using ObservableCollections;
using R3;

namespace App.Scripts.SceneCubics.Features.Level
{
  public class LevelModel
  {
    private readonly ObservableList<CubeUnit> _cubes = new ObservableList<CubeUnit>();
    private readonly ObservableList<CubeTowerData> _towerCubes = new ObservableList<CubeTowerData>();
    private readonly ReactiveProperty<CubeUnit> _dragCube = new ReactiveProperty<CubeUnit>(null);

    private readonly Subject<(CubeUnit unit, DragEvent dragEvent)> _onCubeDrag = new Subject<(CubeUnit unit, DragEvent dragEvent)>();
    private readonly Subject<(CubeScrollView scrollView, DragEvent dragEvent)> _onCubeScrollViewDrag = new Subject<(CubeScrollView scrollView, DragEvent dragEvent)>();

    public IReadOnlyObservableList<CubeUnit> Cubes => _cubes;
    public IReadOnlyObservableList<CubeTowerData> TowerCubes => _towerCubes;
    public ReadOnlyReactiveProperty<CubeUnit> DragCube => _dragCube;

    public Observable<(CubeUnit unit, DragEvent dragEvent)> OnCubeDrag => _onCubeDrag;
    public Observable<(CubeScrollView scrollView, DragEvent dragEvent)> OnCubeScrollViewDrag => _onCubeScrollViewDrag;

    public void SetDragCube(CubeUnit cubeUnit) => _dragCube.Value = cubeUnit;

    public void AddTowerCube(CubeTowerData cubeTower) => _towerCubes.Add(cubeTower);
    public void RemoveTowerCube(CubeTowerData cubeTower) => _towerCubes.Remove(cubeTower);

    public void AddCube(CubeUnit cubeUnit)
    {
      _cubes.Add(cubeUnit);
      cubeUnit.OnDrag.Subscribe(dragEvent => _onCubeDrag.OnNext((cubeUnit, dragEvent)))
        .AddTo(cubeUnit.UnitDisposable);
    }

    public void RemoveCube(CubeUnit cubeUnit)
    {
      _cubes.Remove(cubeUnit);
      cubeUnit.UnitDisposable?.Dispose();
    }

    public void SubscribeCubeScrollView(CubeScrollView scrollView)
    {
      scrollView.OnDrag.Subscribe(dragEvent => _onCubeScrollViewDrag.OnNext((scrollView, dragEvent)))
        .AddTo(scrollView.Disposable);
    }
  }
}