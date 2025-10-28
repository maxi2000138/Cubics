using App.Scripts.SceneCubics.Features.CubePlace.Logger.View;

namespace App.Scripts.SceneCubics.Features.CubePlace.Logger
{
  public class CubePlaceLogger : ICubePlaceLogger
  {
    private readonly CubePlaceLogView _logView;
    
    public CubePlaceLogger(CubePlaceLogView logView)
    {
      _logView = logView;
    }
    
    public void LogCubePlaced() => LogText("#cube_placed");
    public void LogCubeRemovedInHole() => LogText("#cube_removed_in_hole");
    public void LogCubeReturnedToTower() => LogText("#cube_returned_to_tower");
    public void LogRemoveUnplacedCube() => LogText("#remove_unplaced_cube");
    public void LogHeightLimit() => LogText("#build_height_limit");

    private void LogText(string text) => _logView.DisplayText(text);
  }
}