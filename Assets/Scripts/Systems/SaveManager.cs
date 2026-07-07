using UnityEngine;
using System.IO;
using System.Collections.Generic;
using Game.Data;

public class SaveManager : MonoBehaviour
{
  public static SaveManager Instance;

  public bool resetProgress = false;
  public bool isLock = true;

  private string saveFilePath;
  private GameSaveData saveData;

  void Awake()
  {
    if (Instance == null)
    {
      Instance = this;
      DontDestroyOnLoad(gameObject);
      InitializeSaveSystem();
    }
    else
    {
      Destroy(gameObject);
    }
  }

  void InitializeSaveSystem()
  {

    saveFilePath = Path.Combine(Application.persistentDataPath, "gamesave.dat");

    if (resetProgress) ResetAllProgress();
    else LoadGameData();
  }


  public void SaveGameData()
  {
    try
    {
      saveData.lastPlayedTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
      string json = JsonUtility.ToJson(saveData, true);
      File.WriteAllText(saveFilePath, json);

    }
    catch (System.Exception e)
    {
      Debug.LogError($"保存失败: {e.Message}");
    }
  }

  public void LoadGameData()
  {
    try
    {
      print($"96{File.Exists(saveFilePath)}");
      if (File.Exists(saveFilePath))
      {
        string json = File.ReadAllText(saveFilePath);
        saveData = JsonUtility.FromJson<GameSaveData>(json);
        if (saveData == null)
        {
          CreateNewSaveData();
          return;
        }
        if (saveData.settings == null)
          saveData.settings = new SettingsData();
      }
      else
      {
        CreateNewSaveData();
      }
    }
    catch (System.Exception e)
    {
      Debug.LogError($"加载失败: {e.Message}");
      CreateNewSaveData();
    }
  }

  void CreateNewSaveData()
  {
    saveData = new GameSaveData();
    for (int i = 1; i <= 12; i++)
    {
      saveData.levels.Add(new LevelSaveData(i));
    }
    SaveGameData();
  }

  public LevelSaveData GetLevelData(int levelNumber)
  {
    LevelSaveData level = saveData.levels.Find(l => l.levelNumber == levelNumber);
    if (level == null)
    {
      level = new LevelSaveData(levelNumber);
      saveData.levels.Add(level);
      SaveGameData();
    }
    return level;
  }

  public void UpdateLevelData(int levelNumber, int starCount, float time, int beamCount, bool isCompleted)
  {
    LevelSaveData level = GetLevelData(levelNumber);
    if (starCount > level.starCount)
    {
      int deltaStar = starCount - level.starCount;
      level.starCount = starCount;
      saveData.totalStars += deltaStar;
    }
    if (time > 0 && (level.bestTime == 0 || time < level.bestTime))
    {
      level.bestTime = time;
    }
    level.beamCount = beamCount;
    if (isCompleted && !level.isCompleted)
    {
      level.isCompleted = true;
      int nextLevel = levelNumber + 1;
      LevelSaveData nextLevelData = GetLevelData(nextLevel);
      if (!nextLevelData.isUnlocked)
      {
        nextLevelData.isUnlocked = true;
        if (saveData.lastUnlockedLevel < nextLevel) saveData.lastUnlockedLevel = nextLevel;
      }
    }
    SaveGameData();
  }

  public void UnlockLevel(int levelNumber)
  {
    LevelSaveData level = GetLevelData(levelNumber);
    if (!level.isUnlocked)
    {
      level.isUnlocked = true;
      SaveGameData();
    }
  }

  public int GetTotalStars()
  {
    return saveData.totalStars;
  }

  public List<int> GetUnlockedLevels()
  {
    List<int> unlocked = new List<int>();
    foreach (var level in saveData.levels)
    {
      if (level.isUnlocked)
        unlocked.Add(level.levelNumber);
    }
    return unlocked;
  }

  public int GetUnlockedLevel()
  {
    return saveData.lastUnlockedLevel;
  }

  public bool GetTutorial()
  {
    return saveData.tutorial;
  }

  public void SaveTutorial()
  {
    saveData.tutorial = false;
    SaveGameData();
  }

  public int GetCoins()
  {
    return saveData.coins;
  }

  public void AddCoins(int coins)
  {
    saveData.coins += coins;
    SaveGameData();
  }

  public void ResetAllProgress()
  {
    string savesDirPath = Path.Combine(Application.persistentDataPath, "gamesave.dat");
    if (File.Exists(savesDirPath))
        File.Delete(savesDirPath);
    
    CreateNewSaveData();
    PrefabsSet.currentLevel = 1;
    LoadGameData();
  }

  public bool IsMusicEnabled()
  {
    return saveData.settings != null && saveData.settings.musicEnabled;
  }

  public bool IsSoundEnabled()
  {
    return saveData.settings != null && saveData.settings.soundEnabled;
  }

  public void SetMusicEnabled(bool enabled)
  {
    if (saveData.settings == null)
      saveData.settings = new SettingsData();
    saveData.settings.musicEnabled = enabled;
    SaveGameData();
  }

  public void SetSoundEnabled(bool enabled)
  {
    if (saveData.settings == null)
      saveData.settings = new SettingsData();
    saveData.settings.soundEnabled = enabled;
    SaveGameData();
  }

  void ApplySettings()
  {
    if (Music.instance != null)
      Music.instance.ApplySettings();
    if (Sound.instance != null)
      Sound.instance.ApplySettings();
  }
}
