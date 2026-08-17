// 核心游戏管理器
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Game.Data;
using TMPro;

public class GameController : MonoBehaviour
{
  public static GameController Instance;

  [Header("玩家数据")]
  // public TextMeshProUGUI playerStars;
  public TextMeshProUGUI coinsText;

  [Header("关卡/通关数据")]
  public TextMeshProUGUI aimMirror;
  public TextMeshProUGUI aimBeam;
  [HideInInspector]
  public Level levelData;
  [HideInInspector]
  public TextMeshProUGUI currentLevel;

  [Header("网格设置")]
  [HideInInspector]
  public int gridSize = 4;
  [HideInInspector]
  public float cellSize = 50f;

  [Header("灯塔")]
  public Transform[] lighthouseContainers;
  private Transform lighthouseContainer;
  public GameObject lighthousePrefab; // 顶塔预制体

  [HideInInspector]
  public List<Lighthouse> lighthouses = new List<Lighthouse>();// 所有灯塔

  [Header("网格线")]
  public Transform[] gridLinesContainers;
  public GameObject gridLinePrefab; // 带有 Image 组件的预制体
  public float gridLineWidth = 2;//网格线宽度

  [Header("镜子点")]
  public Transform mirrorContainer; // 交汇点容器
  public GameObject mirrorPrefab; // 交汇点(镜子)预制体（带 Image 和 Button）
  public Dictionary<string, Transform> intersections = new Dictionary<string, Transform>();

  [Header("游戏状态")]
  [HideInInspector]
  public bool isGame = false;

  [Header("统计数据")]
  private int usedMirrorCount = 0;
  private int connectedBeamCount = 0;

  [Header("Panel")]
  public GameObject tutorialPanel;
  public GameObject LoadingPanel;


  [HideInInspector]
  public struct GridBounds
  {
    public float stepSizeX; // 网格总宽度 (或者单步长，根据你的逻辑定义)
    public float stepSizeY; // 网格总高度
    public float minX;      // 左边界 X
    public float maxX;      // 右边界 X
    public float minY;      // 下边界 Y
    public float maxY;      // 上边界 Y
    public Vector2 center;  // 网格中心世界坐标
  }
  public GridBounds Bounds; // 公开访问的边界数据

  private string sceneName = "";

  void Awake()
  {
    if (Instance == null)
      Instance = this;
    else
      Destroy(gameObject);
  }

  void Start()
  {
    sceneName = SceneManager.GetActiveScene().name;
    StartGame();
    CalculateBounds();
  }
  public void StartGame()
  {
    // 判断是否是指定场景
    if (sceneName == "Game")
    {
      LoadingPanel.SetActive(true);
      LoadLevel(PrefabsSet.currentLevel);
      LoadUserData(PrefabsSet.currentLevel);
      if (SaveManager.Instance.GetTutorial() && PrefabsSet.currentLevel == 1) ShowTutorial();
    }
  }
  // ====== 加载玩家数据 ======
  public void LoadUserData(int levelName)
  {
    LevelSaveData playerData = SaveManager.Instance.GetLevelData(levelName);
    if (currentLevel != null)
      currentLevel.text = "关 数 " + playerData.levelNumber.ToString();
    // if (playerStars != null)
    //   playerStars.text = playerData.starCount.ToString();
    if (coinsText != null)
      coinsText.text = SaveManager.Instance.GetCoins().ToString();
  }

  // ====== 加载关卡数据 ======
  public void LoadLevel(int level, int gridSizeCount = 4, bool isLoadFile = true)
  {
    PrefabsSet.progress = 0;
    ClearRuntimeLevelState();

    string levelName = "Level_" + level;
    string path = "Levels/" + levelName;

    levelData = Resources.Load<Level>(path);

    gridSize = levelData && levelData.gridSize == gridSizeCount && isLoadFile ? levelData.gridSize : gridSizeCount;

    if (levelData == null || !isLoadFile) CreateGridEmpty();
    else CreateGrid();

    DrawGridLines();
    ShowClearanceTargetCopy();
    LayoutSetup.MirrorContainer();
    LayoutSetup.LighthouseContainers();
    LayoutSetup.GridLinesContainers();
    if (PrefabsSet.progress >= 4 && sceneName == "Game")
    {
      LoadingPanel.SetActive(false);
      if (!SaveManager.Instance.GetTutorial()) DialogController.instance.ShowDialog(DialogType.Aim);
    }
  }

  private void ClearRuntimeLevelState()
  {
    if (lighthouses != null)
      lighthouses.Clear();

    if (intersections != null)
      intersections.Clear();
  }

  // ====== 1.创建“灯塔” ======
  void CreateGrid()
  {
    float x = 0, y = 0;
    for (int i = 0; i < levelData.lighthouses.Count; i++)
    {
      LighthouseData lighthouse = levelData.lighthouses[i];
      CreateLighthouse(lighthouse.position.x, lighthouse.position.y, lighthouse.side, lighthouse.index);
    }
  }

  // 创建“灯塔” 空关卡
  void CreateGridEmpty()
  {
    // 创建每格占位宽高
    float x = 0, y = 0;
    for (int i = 0; i < gridSize; i++)
    {
      // 上边 A,B,C...
      CreateLighthouse(x, y, "Top", "-");

      // 移动到下一行
      // 下边 D,E,F...
      CreateLighthouse(x, y, "Bottom", "-");

      // 左边
      if (i >= 0 && i < gridSize)
      {
        CreateLighthouse(x, y, "Left", "-");
      }

      // 右边
      if (i >= 0 && i < gridSize)
      {
        CreateLighthouse(x, y, "Right", "-");
      }
    }
  }

  void CreateLighthouse(float x, float y, string side, string index)
  {
    switch (side)
    {
      case "Top":
        lighthouseContainer = lighthouseContainers[0];
        break;
      case "Right":
        lighthouseContainer = lighthouseContainers[1];
        break;
      case "Bottom":
        lighthouseContainer = lighthouseContainers[2];
        break;
      case "Left":
        lighthouseContainer = lighthouseContainers[3];
        break;
    }
    GameObject pointObj = Instantiate(lighthousePrefab, new Vector3(x, y, 0), Quaternion.identity, lighthouseContainer);
    Lighthouse lighthouse = pointObj.GetComponent<Lighthouse>();
    if (lighthouse != null)
    {
      lighthouse.Initialize(side, index);
      lighthouses.Add(lighthouse);
    }
  }

  // ====== 2.绘制网格线 ======
  void DrawGridLines()
  {
    if (gridLinesContainers == null || gridLinesContainers.Length < 2) return;

    Vector2 size = gridLinesContainers[0].GetComponent<RectTransform>().rect.size;
    int lineCount = gridSize;
    // 横线
    for (int row = 0; row < lineCount; row++)
    {
      CreateVline(size.x, gridLineWidth/* , i */);
      CreateHline(size.y, gridLineWidth/* , i */);
      for (int col = 0; col < lineCount; col++)
      {

        CreateIntersections(row, col);
      }
    }
    PrefabsSet.progress++;
  }
  // 创建横线
  void CreateVline(float x, float linwidth/* , int i */)
  {
    GameObject line = Instantiate(gridLinePrefab, gridLinesContainers[1]);
    RectTransform rect = line.GetComponent<RectTransform>();

    // 获取子元素 Image 组件
    Image lineImage = line.GetComponentInChildren<Image>();
    if (lineImage != null)
    {
      // 通过 Image 的 RectTransform 设置高宽
      RectTransform imageRect = lineImage.GetComponent<RectTransform>();
      imageRect.sizeDelta = new Vector2(x, linwidth); // 宽=容器宽度，高=1
    }
  }
  // 创建竖线
  void CreateHline(float y, float linwidth/* , int i */)
  {
    GameObject line = Instantiate(gridLinePrefab, gridLinesContainers[0]);
    RectTransform rect = line.GetComponent<RectTransform>();

    // 获取子元素 Image 组件
    Image lineImage = line.GetComponentInChildren<Image>();
    if (lineImage != null)
    {
      // 通过 Image 的 RectTransform 设置高宽
      RectTransform imageRect = lineImage.GetComponent<RectTransform>();
      imageRect.sizeDelta = new Vector2(linwidth, y); // 宽=1，高=容器高度
    }
  }

  // ====== 3.创建所有交汇点(镜子占位) ======
  void CreateIntersections(int row, int col)
  {
    string key = $"Mirror_{row}_{col}";

    // 实例化交汇点预制体
    GameObject mirrorObj = Instantiate(mirrorPrefab, mirrorContainer);
    mirrorObj.name = key;

    RectTransform rect = mirrorObj.GetComponent<RectTransform>();

    // 设置交汇点位置
    rect.sizeDelta = new Vector2(cellSize, cellSize);
    rect.anchoredPosition = new Vector2(col * cellSize, row * cellSize);

    // 存储交汇点引用，用于后续操作
    intersections.Add(key, mirrorObj.transform);
  }

  // ====== 计算网格边界 ======
  void CalculateBounds()
  {
    if (gridLinesContainers == null || gridLinesContainers.Length == 0) return;

    RectTransform rectTransform = gridLinesContainers[0].GetComponent<RectTransform>();
    if (rectTransform == null) return;

    // 获取网格容器的世界中心
    Bounds.center = rectTransform.position;

    //  计算网格的总物理尺寸
    Vector2 size = rectTransform.rect.size;
    float totalWidth = size.x;
    float totalHeight = size.y;

    // 赋值给 Bounds 结构体
    Bounds.stepSizeX = totalWidth;
    Bounds.stepSizeY = totalHeight;

    //  计算四个边界的世界坐标 (假设网格以容器中心为中心)
    Bounds.minX = Bounds.center.x - totalWidth / 2f;
    Bounds.maxX = Bounds.center.x + totalWidth / 2f;
    Bounds.minY = Bounds.center.y - totalHeight / 2f;
    Bounds.maxY = Bounds.center.y + totalHeight / 2f;
  }


  // ========= 发射所有光束 =========
  public void ShootAllBeams()
  {
    if (isGame == true) return;
    if (tutorialPanel != null) tutorialPanel.SetActive(false);
    isGame = true;

    Ray.Instance.ClearBeams();
    // 关闭网格线容器
    LayoutSetup.GridLinesStatus(false);
    // 启动新的序列协程
    StartCoroutine(ShootBeamsSequence());
  }
  // 协程：发射光束
  private IEnumerator ShootBeamsSequence()
  {
    // 定义发射顺序对应的 lighthouseContainers 索引
    // 方向索引 (0:上, 1:右, 2:下, 3:左)
    int[] sequence = new int[] { 0 };
    foreach (int containerIndex in sequence)
    {
      if (containerIndex < 0 || containerIndex >= lighthouseContainers.Length) continue;

      Transform container = lighthouseContainers[containerIndex];

      // 执行当前方向的光束发射，并等待其全部完成
      yield return StartCoroutine(EmitDirectionBeams(container, containerIndex));

      // 方向切换之间的短暂停顿
      yield return new WaitForSeconds(Ray.Instance.directionChangeDelay);
    }
    // print("All beams emitted.");

    if (sceneName == "Game") GameCompleted();
    else isGame = false;

  }
  // 协程：处理单个方向内所有灯塔的依次发射
  private IEnumerator EmitDirectionBeams(Transform container, int directionIndex)
  {
    if (container == null) yield break;
    int childCount = container.childCount;

    // 遍历方向
    // 下边(2)需要从右到左 -> 反向遍历
    // 左边(3)需要从下到上 -> 反向遍历
    // 上边(0)和右边(1)保持默认顺序 (正向遍历)
    bool isReverse = (directionIndex == 2 || directionIndex == 3);

    if (isReverse)
    {
      // 反向遍历: 从最后一个子物体到第一个
      for (int i = childCount - 1; i >= 0; i--)
      {
        Transform child = container.GetChild(i);
        Lighthouse lighthouse = child.GetComponent<Lighthouse>();

        if (lighthouse != null)
        {
          lighthouse.ShootBeam();
          yield return new WaitForSeconds(Ray.Instance.beamAnimationDuration);
        }
      }
    }
    else
    {
      // 正向遍历: 从第一个子物体到最后一个
      for (int i = 0; i < childCount; i++)
      {
        // int i = 0;
        Transform child = container.GetChild(i);
        Lighthouse lighthouse = child.GetComponent<Lighthouse>();

        if (lighthouse != null)
        {
          lighthouse.ShootBeam();
          yield return new WaitForSeconds(Ray.Instance.beamAnimationDuration);
        }
      }
    }
  }


  // ========= 重置本关游戏 =========
  public void ResetGame()
  {
    if (isGame) return;
    if (Ray.Instance != null)
    {
      Ray.Instance.ClearBeams();
    }

    LayoutSetup.GridLinesStatus(true);
    LayoutSetup.MirrorStatus();
  }
  // 清除
  public void ClearLevel()
  {
    // 网线容器清除
    LayoutSetup.ClearGridLines();
    // 灯塔容器清除
    LayoutSetup.ClearLighthouses();
    // 镜子容器清除
    LayoutSetup.ClearMirrors();

    ClearRuntimeLevelState();
    PrefabsSet.progress = 0;
  }

  // 目标文案
  void ShowClearanceTargetCopy()
  {
    if (sceneName == "Game" && levelData != null)
    {
      if (aimBeam != null)
        aimBeam.text = levelData.beamCount.ToString();
      // 目标镜子数不再对外显示，隐藏整个 Mirror 行（标签+数字）
      if (aimMirror != null && aimMirror.transform.parent != null)
        aimMirror.transform.parent.gameObject.SetActive(false);
    }
  }

  // 获取使用的镜子数量 
  public int GetUsedMirrorCount()
  {
    usedMirrorCount = 0;

    if (mirrorContainer == null) return 0;

    foreach (Transform child in mirrorContainer)
    {
      Mirror mirror = child.GetComponent<Mirror>();
      if (mirror != null)
      {
        BoxCollider2D collider = mirror.GetComponent<BoxCollider2D>();
        if (collider != null && collider.isTrigger == true)
        {
          usedMirrorCount++;
        }
      }
    }

    return usedMirrorCount;
  }
  // 获取连接成功的光束数量 
  public int GetConnectedBeamCount()
  {
    connectedBeamCount = 0;

    if (Ray.Instance == null) return 0;

    connectedBeamCount = Ray.Instance.GetActiveBeamPaths();

    return connectedBeamCount;
  }
  //  检查是否通关
  // 返回星星数，0 表示失败；成功/失败仅由光束数判定，星星按镜子用量分档
  public int CheckLevelCompletion()
  {
    int usedMirrors = GetUsedMirrorCount();
    int connectedBeams = GetConnectedBeamCount();

    bool beamsCorrect = connectedBeams >= levelData.beamCount;

    PrefabsSet.clearanceBeam = $"{connectedBeams}/{levelData.beamCount}";

    if (!beamsCorrect)
    {
      return 0;
    }

    // 星星分档：镜子少于目标 3 星，等于目标 2 星，多于目标 1 星
    int stars;
    if (usedMirrors < levelData.mirrorCount)
    {
      stars = 3;
    }
    else if (usedMirrors == levelData.mirrorCount)
    {
      stars = 2;
    }
    else
    {
      stars = 1;
    }

    SaveManager.Instance.UpdateLevelData(PrefabsSet.currentLevel, stars, 1f, connectedBeams, true);
    //print($"🎉 {PrefabsSet.currentLevel}关卡完成！");
    return stars;
  }
  // ====== 通关 ======
  void GameCompleted()
  {
    isGame = false;
    // 星星数大于 0 表示通关成功
    int stars = CheckLevelCompletion();
    if (stars > 0)
    {
      SaveManager.Instance.AddCoins(10);
      DialogController.instance.ShowDialog(DialogType.Win);
    }
    else
    {
      DialogController.instance.ShowDialog(DialogType.Fail);
      // print("关卡未完成，继续努力！");
    }
  }
  // 显示教程
  void ShowTutorial()
  {
    SaveManager.Instance.SaveTutorial();
    tutorialPanel.SetActive(true);
  }
}