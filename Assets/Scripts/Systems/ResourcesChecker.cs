using UnityEngine;
using System.IO;

public class ResourcesChecker : MonoBehaviour
{
  void Start()
  {
    Debug.Log("=== Resources 检查开始 ===");

    CheckResourcesFolder();
    CheckLevelFiles();
    TestLoadLevels();

    Debug.Log("=== Resources 检查结束 ===");
  }

  void CheckResourcesFolder()
  {
    string resourcesPath = Path.Combine(Application.dataPath, "Resources");
    Debug.Log($"Resources 文件夹路径: {resourcesPath}");
    Debug.Log($"Resources 文件夹是否存在: {Directory.Exists(resourcesPath)}");

    if (Directory.Exists(resourcesPath))
    {
      string[] files = Directory.GetFiles(resourcesPath, "*", SearchOption.AllDirectories);
      Debug.Log($"Resources 文件夹中的文件数量: {files.Length}");

      foreach (string file in files)
      {
        if (!file.EndsWith(".meta"))
        {
          Debug.Log($"  - {file}");
        }
      }
    }
  }

  void CheckLevelFiles()
  {
    Debug.Log("\n--- 检查关卡文件 ---");

    for (int i = 1; i <= 4; i++)
    {
      string levelName = $"Level_{i}";
      string path = $"Levels/{levelName}";

      Level levelData = Resources.Load<Level>(path);

      if (levelData != null)
      {
        Debug.Log($"✅ {path} 加载成功 - 关卡名: {levelData.levelName}, 网格大小: {levelData.gridSize}");
      }
      else
      {
        Debug.LogError($"❌ {path} 加载失败！文件可能缺失或路径错误");
      }
    }
  }

  void TestLoadLevels()
  {
    Debug.Log("\n--- 测试加载所有 Levels 子文件夹中的文件 ---");

        Level[] allLevels = Resources.LoadAll<Level>("Levels");
    Debug.Log($"通过 LoadAll 找到的文件数量: {allLevels.Length}");

    foreach (Level asset in allLevels)
    {
      Debug.Log($"  - {asset.name}");
    }
  }
}