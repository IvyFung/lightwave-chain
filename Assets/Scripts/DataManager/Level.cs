
using Game.Data;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Level_", menuName = "Game/Level Data")]
public class Level : ScriptableObject
{
  public string levelName = "Level_";
  public List<LighthouseData> lighthouses = new List<LighthouseData>();

  public int gridSize = 4;

  public int mirrorCount = 1;
  public int beamCount = 1;
}