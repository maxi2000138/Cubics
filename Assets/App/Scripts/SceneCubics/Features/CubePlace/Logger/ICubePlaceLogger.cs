namespace App.Scripts.SceneCubics.Features.CubePlace.Logger
{
  public interface ICubePlaceLogger
  {
    void LogCubePlaced();
    void LogCubeRemovedInHole();
    void LogCubeReturnedToTower();
    void LogRemoveUnplacedCube();
    void LogHeightLimit();
  }
}