// Assets/Scripts/Managers/EditorController.cs
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using System.IO;
using Game.Data;

public class EditorController : MonoBehaviour
{
  public static EditorController Instance;

  [SerializeField]
  public Object[] forceInclude;
  // public GameObject lighthousePrefab;
  // public Transform lighthouseContainers;

  [Header("设置关卡数据")]
  public TMP_InputField levelDataText;
  public TMP_InputField gridDataText;
  public TMP_InputField mirrorDataText;
  public TMP_InputField beamDataText;


  [Header("Current Level")]
  private Level currentLevelData;
  private string levelName;
  private bool isLoadFile = true;

  void Awake()
  {
    if (Instance == null) Instance = this;
    else Destroy(gameObject);
  }

  void Start()
  {
    LoadLevelByName();
  }
  // 通过关卡名称动态加载
  public void LoadLevelByName(bool isLoad = true)
  {
    levelName = "Level_" + Utils.getInt(levelDataText.text);
    isLoadFile = isLoad;

    string path = "Levels/" + levelName;
    Level data = Resources.Load<Level>(path);

    currentLevelData = data;
    print("加载关卡: " + levelName + " " + currentLevelData);
    SetAndLoadLevel(currentLevelData);
  }
  // 外部调用设置并加载// ... existing code ...
  public void SetAndLoadLevel(Level levelData)
  {
    ClearLevel();
    if (levelData == null)
    {
      Level defaultData = GenerateDefaultLevel(levelName);
      currentLevelData = defaultData;
      SaveLevel();

      //UnityEditor.AssetDatabase.Refresh();

      string path = "Levels/" + levelName;//
      Level loadedData = Resources.Load<Level>(path);

      if (loadedData != null)
      {
        currentLevelData = loadedData;
      }

      StartCoroutine(LoadGameWithDelay());
      return;
    }

    currentLevelData = levelData;

    if (isLoadFile)
      SetTMPData();

    StartCoroutine(LoadGameWithDelay());
  }

  void SetTMPData()
  {
    gridDataText.text = currentLevelData.gridSize.ToString();
    mirrorDataText.text = currentLevelData.mirrorCount.ToString();
    beamDataText.text = currentLevelData.beamCount.ToString();
  }
  // 清除
  public void ClearLevel()
  {
    GameController.Instance?.ClearLevel();
  }

  // 生成文件默认关卡数据
  private Level GenerateDefaultLevel(string levelName)
  {
    Level newData = ScriptableObject.CreateInstance<Level>();
    newData.name = levelName; // ScriptableObject 的内部名称
    newData.levelName = levelName; // 你的自定义字段

    // 初始化列表
    newData.gridSize = 4;
    newData.mirrorCount = 0;
    newData.beamCount = 0;
    newData.lighthouses = new List<LighthouseData>();

    return newData;
  }

  // 加载游戏卡
  public IEnumerator LoadGameWithDelay()
  {
    int gridSizeValue = Utils.getInt(gridDataText.text);
    yield return new WaitForSeconds(0.5f);

    if (GameController.Instance != null)
    {
      int level = Utils.getInt(levelDataText.text);
      levelName = "Level_" + level;
      GameController.Instance.LoadLevel(level, gridSizeValue, isLoadFile);
    }
  }

  // 保存关卡数据
  public void SaveLevel()
  {
#if UNITY_EDITOR
        Debug.Log($"========== 开始保存{currentLevelData.levelName}关卡数据  ==========");
        // string levelName = "Level_" + getInt(levelDataText);
        string fileName = levelName + ".asset";
        string path = "Assets/Resources/Levels/" + fileName;

        // 确保目录存在
        if (!Directory.Exists("Assets/Resources/Levels"))
        {
          Directory.CreateDirectory("Assets/Resources/Levels");
        }
        
        // 创建新的 Level 实例或更新现有的
        currentLevelData.gridSize = Utils.getInt(gridDataText.text);
        currentLevelData.mirrorCount = Utils.getInt(mirrorDataText.text);
        currentLevelData.beamCount = Utils.getInt(beamDataText.text);
        currentLevelData.lighthouses = CollectLighthouseData();

        // 保存为 .asset 文件
        if(!File.Exists(path)){
          UnityEditor.AssetDatabase.CreateAsset(currentLevelData, path);
        }
        UnityEditor.AssetDatabase.SaveAssets();
        UnityEditor.AssetDatabase.Refresh();

    
#else
    Debug.LogWarning("Save function only works in Unity Editor mode.");
#endif
  }

  // 捕获灯塔数据
  public List<LighthouseData> CollectLighthouseData()
  {
    // 捕获灯塔
    List<LighthouseData> lighthouses = new List<LighthouseData>();
    GameObject[] lighthouseObjs = GameObject.FindGameObjectsWithTag("Lighthouse"); // 确保灯塔有 "Lighthouse" Tag

    foreach (var obj in lighthouseObjs)
    {
      GameObject parentObject = obj.transform.parent.gameObject;
      Transform childTransform = obj.transform.Find("Text");
      TMP_InputField Text = childTransform.GetComponent<TMP_InputField>();

      lighthouses.Add(new LighthouseData
      {
        side = parentObject.name,
        index = Text.text,
        name = obj.name,
        position = obj.transform.position
      });
    }
    return lighthouses;
  }
}