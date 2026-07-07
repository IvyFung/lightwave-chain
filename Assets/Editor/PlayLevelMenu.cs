using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class PlayLevelMenu
{
  // 保存当前打开的场景，用于退出Play模式后恢复
  private static string previousScenePath;

  // 查找场景路径
  private static string FindScenePath(string sceneName)
  {
    // 优先从Build Settings中查找
    foreach (var scene in EditorBuildSettings.scenes)
    {
      if (System.IO.Path.GetFileNameWithoutExtension(scene.path).Equals(sceneName))
      {
        return scene.path;
      }
    }

    // 如果Build Settings中没有，尝试在Assets中搜索
    string[] guids = AssetDatabase.FindAssets($"t:Scene {sceneName}");
    foreach (string guid in guids)
    {
      string path = AssetDatabase.GUIDToAssetPath(guid);
      if (System.IO.Path.GetFileNameWithoutExtension(path).Equals(sceneName))
      {
        return path;
      }
    }

    return null;
  }


  [MenuItem("Tools/Sence/Level %#L")] // Ctrl+Shift+L 快捷键
  public static void PlayLevel()
  {
    // 记录当前场景（用于恢复）
    previousScenePath = EditorSceneManager.GetActiveScene().path;

    // 保存当前场景修改（弹出对话框询问）
    if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
    {
      Debug.Log("用户取消了场景切换");
      return;
    }

    // 查找Level场景
    string levelScenePath = FindScenePath("Level");

    if (string.IsNullOrEmpty(levelScenePath))
    {
      Debug.LogError("找不到Level场景！请确保：\n" +
                    "1. 场景名称正确\n" +
                    "2. 场景已添加到Build Settings中");
      return;
    }

    // 打开Level场景
    EditorSceneManager.OpenScene(levelScenePath);

    // 进入Play模式
    // EditorApplication.isPlaying = true;
  }

  [MenuItem("Tools/Sence/Game %#G")] // Ctrl+Shift+L 快捷键
  static void PlayGame()
  {

    // 记录当前场景（用于恢复）
    previousScenePath = EditorSceneManager.GetActiveScene().path;

    // 保存当前场景修改（弹出对话框询问）
    if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
    {
      Debug.Log("用户取消了场景切换");
      return;
    }

    // 查找Game场景
    string gameScenePath = FindScenePath("Game");

    if (string.IsNullOrEmpty(gameScenePath))
    {
      return;
    }

    // 打开Game场景
    EditorSceneManager.OpenScene(gameScenePath);
  }

  [MenuItem("Tools/Sence/Editor %#E")] // Ctrl+Shift+L 快捷键
  static void PlayEditor()
  {

    // 记录当前场景（用于恢复）
    previousScenePath = EditorSceneManager.GetActiveScene().path;

    // 保存当前场景修改（弹出对话框询问）
    if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
    {
      Debug.Log("用户取消了场景切换");
      return;
    }

    // 查找Editor场景
    string editorScenePath = FindScenePath("Editor");

    if (string.IsNullOrEmpty(editorScenePath))
    {
      return;
    }

    // 打开Editor场景
    EditorSceneManager.OpenScene(editorScenePath);

    // 进入Play模式
    EditorApplication.isPlaying = true;
  }

  [MenuItem("Tools/Sence/Loading %#P")] // Ctrl+Shift+L 快捷键
  static void PlayLoading()
  {

    // 记录当前场景（用于恢复）
    previousScenePath = EditorSceneManager.GetActiveScene().path;

    // 保存当前场景修改（弹出对话框询问）
    if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
    {
      Debug.Log("用户取消了场景切换");
      return;
    }

    // 查找Editor场景
    string editorScenePath = FindScenePath("Loading");

    if (string.IsNullOrEmpty(editorScenePath))
    {
      return;
    }

    // 打开Editor场景
    EditorSceneManager.OpenScene(editorScenePath);

  }
}