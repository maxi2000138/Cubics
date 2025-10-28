using App.Scripts.Libs.StateMachine;
using App.Scripts.Libs.Systems;
using UnityEngine;

namespace App.Scripts.SceneCubics.States
{
  public class StateProcessGame : GameState
  {
    private readonly SystemsGroup _gameSystems;

    public StateProcessGame(SystemsGroup gameSystems)
    {
      _gameSystems = gameSystems;
    }

    public override void OnEnterState()
    {
      _gameSystems.Init();
    }

    public override void Tick()
    {
      _gameSystems.Tick(Time.deltaTime);
    }

    public override void OnExitState()
    {
      _gameSystems.Cleanup();
    }
  }
}