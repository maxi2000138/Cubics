using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.Cube.View.Factory;
using App.Scripts.SceneCubics.Features.Level;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Factory
{
  public class GameFactory : IGameFactory
  {
    private readonly Vector2 _farAway = new Vector2(-999f, -999f);
    
    private readonly ICubeViewFactory _cubeViewFactory;
    private readonly LevelModel _levelModel;
    
    public GameFactory(ICubeViewFactory cubeViewFactory, LevelModel levelModel)
    {
      _cubeViewFactory = cubeViewFactory;
      _levelModel = levelModel;
    }
    
    public CubeUnit CreateCube(CubeModel cubeModel, Vector2 cubeSize) => 
      CreateCube(cubeModel, DefaultCubeRect(cubeSize));

    public CubeUnit CreateCube(CubeModel cubeModel, Rect rect, Transform parent = null)
    {
      var cubeUnit = new CubeUnit(cubeModel, rect);
      var cubeView = _cubeViewFactory.CreateCubeView(cubeModel, rect, parent);
      
      cubeUnit.UpdateView(cubeView);
      
      _levelModel.AddCube(cubeUnit);
      return cubeUnit;
    }
    
    public void RemoveCube(CubeUnit cubeUnit)
    {
      _levelModel.RemoveCube(cubeUnit);
      cubeUnit.Remove();
    }

    private Rect DefaultCubeRect(Vector2 cubeSize) => new Rect(_farAway, cubeSize);
  }
}