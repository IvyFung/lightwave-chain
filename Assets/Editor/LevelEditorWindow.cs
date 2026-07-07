// Assets/Editor/LevelEditorWindow.cs
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using TMPro;
using Game.Data;

public class LevelEditorWindow : EditorWindow
{
  private Level currentLevelData;
  private string newLevelName = "Level_";

  [MenuItem("Tools/Level Editor")]
  public static void ShowWindow()
  {
    GetWindow<LevelEditorWindow>("Level Editor");
  }

  private void OnGUI()
  {
    GUILayout.Label("Level Data Management", EditorStyles.boldLabel);
    GUILayout.Space(10);

    // 1. 选择或创建新的 Level
    currentLevelData = (Level)EditorGUILayout.ObjectField("Current Level Asset", currentLevelData, typeof(Level), false);

    GUILayout.Space(10);

    if (currentLevelData == null)
    {
      GUILayout.BeginVertical("HelpBox");
      newLevelName = EditorGUILayout.TextField("New Level Name", newLevelName);
      if (GUILayout.Button("Create New Level Asset"))
      {
        CreateNewLevel();
      }
      GUILayout.EndVertical();
    }
    else
    {
      GUILayout.BeginVertical("HelpBox");
      GUILayout.Label($"Editing: {currentLevelData.name}", EditorStyles.boldLabel);

      if (GUILayout.Button("Save Scene Objects to Asset"))
      {
        SaveSceneToAsset();
      }

      if (GUILayout.Button("Clear Asset Data"))
      {
        ClearAssetData();
      }
      GUILayout.EndVertical();

      GUILayout.Space(10);
      GUILayout.Label("Preview Data", EditorStyles.boldLabel);
      GUILayout.Label($"Lighthouses: {currentLevelData.lighthouses.Count}");
    }
  }

  private void CreateNewLevel()
  {
    string path = EditorUtility.SaveFilePanelInProject("Save Level Data", newLevelName, "asset", "Please enter a file name.");
    if (string.IsNullOrEmpty(path)) return;

    Level newData = ScriptableObject.CreateInstance<Level>();
    newData.levelName = newLevelName;
    AssetDatabase.CreateAsset(newData, path);
    AssetDatabase.SaveAssets();

    currentLevelData = newData;
    Debug.Log("Created new Level Data: " + path);
  }

  private void SaveSceneToAsset()
  {
    if (currentLevelData == null) return;
    if (EditorController.Instance != null)
    {
      Debug.Log($"========== 开始保存{currentLevelData.levelName}关卡数据  ==========");

      GetLighthouses();
      // GetLasers();
      GetMirrorCount();
      GetBeamCount();
    }

    EditorUtility.SetDirty(currentLevelData);
    AssetDatabase.SaveAssets();
  }


  // 捕获灯塔
  void GetLighthouses()
  {
    List<LighthouseData> lighthouses = new List<LighthouseData>();
    lighthouses = EditorController.Instance.CollectLighthouseData();
    currentLevelData.lighthouses = lighthouses;
  }


  // 捕获网格大小
  void GetGridSize()
  {
    int gridSize = Utils.getInt(EditorController.Instance.gridDataText.text);
    currentLevelData.gridSize = gridSize;
  }

  // 捕获镜子数量
  void GetMirrorCount()
  {
    int mirrorCount = Utils.getInt(EditorController.Instance.mirrorDataText.text);
    currentLevelData.mirrorCount = mirrorCount;
  }

  // 捕获光束数量
  void GetBeamCount()
  {
    int beamCount = Utils.getInt(EditorController.Instance.beamDataText.text);
    currentLevelData.beamCount = beamCount;
  }

  private void ClearAssetData()
  {
    if (currentLevelData == null) return;

    if (EditorUtility.DisplayDialog("Clear Data", "Are you sure you want to clear all data in this asset?", "Yes", "No"))
    {
      currentLevelData.lighthouses.Clear();
      EditorUtility.SetDirty(currentLevelData);
      AssetDatabase.SaveAssets();
      Debug.Log($"已清除{currentLevelData.levelName}关卡数据 ");

    }
  }

  private Vector2 GetDirectionFromSide(string side)
  {
    switch (side)
    {
      case "上": return Vector2.down;
      case "下": return Vector2.up;
      case "左": return Vector2.right;
      case "右": return Vector2.left;
      default: return Vector2.zero;
    }
  }
}