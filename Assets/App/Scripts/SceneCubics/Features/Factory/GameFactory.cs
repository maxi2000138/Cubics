using App.Scripts.SceneCubics.Features.Cube;
using App.Scripts.SceneCubics.Features.Cube.Factory;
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
    
    public CubeUnit CreatePaletteCube(CubeModel cubeModel, Vector2 cubeSize)
    {
      var cubeUnit = CreateCubeWithView(cubeModel, DefaultCubeRect(cubeSize));
      _levelModel.AddPaletteCube(cubeUnit);
      
      return cubeUnit;
    }

    public CubeUnit CreateGameCube(CubeModel cubeModel, Rect rect)
    {
      var cubeUnit = CreateCubeWithView(cubeModel, rect);
      _levelModel.AddGameCube(cubeUnit);
      
      return cubeUnit;
    }
    
    private CubeUnit CreateCubeWithView(CubeModel cubeModel, Rect rect)
    {
      var cubeUnit = new CubeUnit(cubeModel);
      var cubeView = _cubeViewFactory.CreateCubeView(cubeModel, rect);
      
      cubeUnit.UpdateView(cubeView);
      return cubeUnit;
    }
    
    private Rect DefaultCubeRect(Vector2 cubeSize) => new Rect(_farAway, cubeSize);
  }
}