using System.Collections.Generic;
using App.Scripts.SceneCubics.Features.Cube;
using UnityEngine;

namespace App.Scripts.SceneCubics.Features.CubeScroll
{
  public class CubeScrollView : MonoBehaviour
  {
    [SerializeField] private Transform _cubeParent;
    
    private List<CubeUnit> _cubes = new List<CubeUnit>();
    
    public void AddCube(CubeUnit cubeUnit)
    {
      cubeUnit.View.SetParent(_cubeParent);
      
      _cubes.Add(cubeUnit);
    }
    
    public void RemoveCube(CubeUnit cubeUnit)
    {
      cubeUnit.View.SetParent(null);
      
      _cubes.Remove(cubeUnit);
    }
  }
}