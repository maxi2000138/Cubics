using System.Linq;
using App.Scripts.Infrastructure.StaticData;
using App.Scripts.SceneCubics.Features.Cube.Config;
using App.Scripts.SceneCubics.Features.Cube.View;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Cube.Factory
{
  public class CubeViewFactory : ICubeViewFactory
  {
    private readonly CubeView _cubeViewPrefab;
    private readonly IStaticDataService _staticData;
    
    public CubeViewFactory(CubeView cubeViewPrefab, IStaticDataService staticData)
    {
      _cubeViewPrefab = cubeViewPrefab;
      _staticData = staticData;
    }
    
    public CubeView CreateCubeView(CubeModel cubeModel, Rect rect)
    {
      var cubeView = Object.Instantiate(_cubeViewPrefab, rect.position, Quaternion.identity);

      cubeView.SetSprite(CubeColor(cubeModel).Sprite);
      ApplyRectScale(cubeView, rect);
      
      return cubeView;
    }
    
    private void ApplyRectScale(CubeView cubeView, Rect rect) 
    {
      var native = cubeView.rectTransform.rect;
      var scaleX = rect.width  / native.width;
      var scaleY = rect.height / native.height;
      cubeView.localScale = new Vector2(scaleX, scaleY);
    }
    
    private CubeInfo CubeColor(CubeModel cubeModel) => _staticData.CubesInfo.Data.Cubes.First(x => x.Color == cubeModel.Color);
  }
}