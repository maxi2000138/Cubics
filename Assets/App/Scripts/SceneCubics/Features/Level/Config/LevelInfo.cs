using System;
using System.Collections.Generic;
using App.Scripts.SceneCubics.Features.Cube.Data;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.Level.Config
{
  [Serializable]
  public class LevelInfo
  {
    public Vector2 CubeSize;
    public List<CubeColor> Cubes;
  }
}