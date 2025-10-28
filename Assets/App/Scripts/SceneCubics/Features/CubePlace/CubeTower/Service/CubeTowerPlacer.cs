using App.Scripts.Infrastructure.GraphicRaycaster;
using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.CubeDrag.View;
using App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Data;
using App.Scripts.SceneCubics.Features.CubePlace.Logger;
using App.Scripts.SceneCubics.Features.Level;
using App.Scripts.Utils;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubePlace.CubeTower.Service
{
  public class CubeTowerPlacer : ICubeTowerPlacer
  {
    private const float HorizontalOffsetFraction = 0.5f;

    private readonly LevelModel _levelModel;
    private readonly DragParent _dragParent;
    private readonly IGraphicRaycaster _raycaster;

    
    public CubeTowerPlacer(LevelModel levelModel, DragParent dragParent, IGraphicRaycaster raycaster)
    {
      _levelModel = levelModel;
      _dragParent = dragParent;
      _raycaster = raycaster;
    }

    public void RemoveFromTowerAndCollapse(CubeUnit cube)
    {
      if (!ContainsInTower(cube, out var index))
        return;

      var removedHeight = cube.Rect.size.y;

      _levelModel.RemoveTowerCube(_levelModel.TowerCubes[index]);
      ShiftCubesAbove(index, removedHeight);
    }

    public bool TryPlaceCube(CubeUnit cube, Vector2 screenPoint)
    {
      if (ContainsInTower(cube, out _))
        return false;

      return TrySetFirstTowerCube(cube, screenPoint, cube.Rect.size)
             || TrySetCubeOnTop(cube, cube.Rect.size);
    }

    public bool IsMaxHeightReached()
    {
      if (_levelModel.TowerCubes.Count == 0)
        return false;

      var topCube = TopCube();
      var cubeHeight = topCube.Cube.Rect.size.y;

      var nextTopPosition = topCube.Position.AddY(cubeHeight);
      return IsWithinTopLimit(nextTopPosition, topCube.Cube.Rect.size) == false;
    }

    private bool TrySetCubeOnTop(CubeUnit cube, Vector2 size)
    {
      if (_levelModel.TowerCubes.Count == 0)
        return false;

      var topCube = TopCube();

      if (IsCubeAbove(cube, topCube) == false)
        return false;

      var targetPos = CalculateTargetPosition(topCube, size);

      if (IsWithinTopLimit(targetPos, size) == false)
        return false;

      PlaceCube(cube, targetPos);
      return true;
    }

    private bool TrySetFirstTowerCube(CubeUnit cube, Vector2 screenPoint, Vector2 size)
    {
      if (_levelModel.TowerCubes.Count > 0)
        return false;

      if (_raycaster.RaycastParent<CubeTowerArea>(screenPoint) == null)
        return false;

      if (cube.Rect.position.y + size.y > TopLimitY())
        return false;

      PlaceCube(cube, cube.Rect.position);
      return true;
    }
    
    private void ShiftCubesAbove(int index, float removedHeight)
    {
      for (int i = index; i < _levelModel.TowerCubes.Count; i++)
      {
        var data = _levelModel.TowerCubes[i];
        var newPos = data.Position + new Vector2(0f, -removedHeight);
        data.Cube.MoveTo(newPos);
        data.Position = newPos;
      }
    }

    private bool IsCubeAbove(CubeUnit cube, CubeTowerData topData)
    {
      var basePos = topData.Position;
      var baseSize = topData.Cube.Rect.size;
      var cubePos = cube.Rect.position;
      var cubeSize = cube.Rect.size;

      var horizontalThreshold = Mathf.Max(baseSize.x, cubeSize.x);
      var horizontallyAligned = Mathf.Abs(cubePos.x - basePos.x) <= horizontalThreshold;
      var verticallyAbove = cubePos.y >= basePos.y;
      return horizontallyAligned && verticallyAbove;
    }

    private Vector2 CalculateTargetPosition(CubeTowerData topData, Vector2 cubeSize)
    {
      var randomOffsetX = Random.Range(-cubeSize.x * HorizontalOffsetFraction, cubeSize.x * HorizontalOffsetFraction);
      var topPos = topData.Position;
      var topSize = topData.Cube.Rect.size;
      return new Vector2(topPos.x + randomOffsetX, topPos.y + topSize.y);
    }

    private void PlaceCube(CubeUnit cube, Vector2 position)
    {
      cube.MoveTo(position);
      _levelModel.AddTowerCube(new CubeTowerData(cube, position));
    }

    private bool ContainsInTower(CubeUnit cube, out int index)
    {
      index = -1;
      for (var i = 0; i < _levelModel.TowerCubes.Count; i++)
      {
        if (_levelModel.TowerCubes[i].Cube == cube)
        {
          index = i;
          return true;
        }
      }
      return false;
    }

    private CubeTowerData TopCube() => _levelModel.TowerCubes[^1];
    private float TopLimitY() => _dragParent.rectTransform.rect.yMax;
    private bool IsWithinTopLimit(Vector2 targetPos, Vector2 cubeSize) => targetPos.y - cubeSize.y / 2f <= TopLimitY();
  }
}
