// Assets/Scripts/Levels/LevelData.cs
using UnityEngine;
using System.Collections.Generic;
using System;

namespace Game.Data
{
  [Serializable]
  public class LighthouseData
  {
    public string index;
    public string name;
    public string side;
    public Vector2 position;
  }

  [Serializable]
  public class LevelSaveData
  {
    public int levelNumber;
    public int starCount;
    public float bestTime;
    public int beamCount;
    public bool isUnlocked;
    public bool isCompleted;

    public LevelSaveData(int levelNumber)
    {
      this.levelNumber = levelNumber;
      this.starCount = 0;
      this.bestTime = 0f;
      this.beamCount = 0;
      this.isUnlocked = (levelNumber == 1);
      this.isCompleted = false;
    }
  }

  [Serializable]
  public class SettingsData
  {
    public bool musicEnabled = true;
    public bool soundEnabled = true;
  }

  [Serializable]
  public class GameSaveData
  {
    public int version = 2;
    public bool tutorial = true;
    public int lastUnlockedLevel = 1;
    public int totalStars = 0;
    public int coins = 0;
    public SettingsData settings = new SettingsData();
    public string lastPlayedTime;
    public List<LevelSaveData> levels = new List<LevelSaveData>();
  }

  public class SlotInfo
  {
    public int slotIndex;
    public bool hasData;
    public int totalStars;
    public int coins;
    public int lastUnlockedLevel;
    public int levelsCompleted;
    public string lastPlayedTime;

    public SlotInfo(int index) { slotIndex = index; }
  }
}