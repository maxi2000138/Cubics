using App.Scripts.SceneCubics.Features.Cube;
using ObservableCollections;

namespace App.Scripts.SceneCubics.Features.Level
{
  public class LevelModel
  {
    private readonly ObservableList<CubeUnit> _paletteCubes = new ();
    private readonly ObservableList<CubeUnit> _gameCubes = new ();
    
    public IReadOnlyObservableList<CubeUnit> GameCubes => _gameCubes;
    public IReadOnlyObservableList<CubeUnit> PaletteCubes => _paletteCubes;
    
    
    public void AddGameCube(CubeUnit cubeUnit) => _gameCubes.Add(cubeUnit);
    public void AddPaletteCube(CubeUnit cubeUnit) => _paletteCubes.Add(cubeUnit);
    
    public void RemoveGameCube(CubeUnit cubeUnit) => _gameCubes.Remove(cubeUnit);
    public void RemovePaletteCube(CubeUnit cubeUnit) => _paletteCubes.Remove(cubeUnit);
  }
}