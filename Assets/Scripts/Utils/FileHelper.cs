// Scripts/Shared/Utilities/FileHelper.cs
using UnityEngine;
using System.IO;
using System.Threading.Tasks;

public static class FileHelper
{
  // 异步保存文件
  public static async Task SaveFileAsync(string filePath, string content)
  {
    using (StreamWriter writer = new StreamWriter(filePath))
    {
      await writer.WriteAsync(content);
    }
  }

  // 异步读取文件
  public static async Task<string> LoadFileAsync(string filePath)
  {
    if (!File.Exists(filePath))
      return null;

    using (StreamReader reader = new StreamReader(filePath))
    {
      return await reader.ReadToEndAsync();
    }
  }

  // 备份存档
  public static void BackupSaveFile(string saveFilePath)
  {
    if (File.Exists(saveFilePath))
    {
      string backupPath = saveFilePath + ".backup";
      File.Copy(saveFilePath, backupPath, true);
      Debug.Log($"存档已备份到: {backupPath}");
    }
  }

  // 恢复存档
  public static bool RestoreBackup(string saveFilePath)
  {
    string backupPath = saveFilePath + ".backup";
    if (File.Exists(backupPath))
    {
      File.Copy(backupPath, saveFilePath, true);
      Debug.Log($"已从备份恢复存档: {backupPath}");
      return true;
    }
    return false;
  }
}