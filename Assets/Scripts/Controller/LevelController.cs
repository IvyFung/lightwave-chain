using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Game.Data;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
  public static LevelController Instance;

  [Header("UI组件")]
  public Transform contentParent;
  public GameObject levelButtonPrefab;

  // [Header("显示信息")]
  // public TextMeshProUGUI totalStarsText;
  // public GameObject levelInfoPanel;
  // public LevelSaveData levelInfoPanel;

  // [HideInInspector]
  private int totalLevels = 100;

  private List<LevelButton> levelButtons = new List<LevelButton>();

  void Awake()
  {
    if (Instance == null)
      Instance = this;
    else
      Destroy(gameObject);
  }
  void Start()
  {
    RefreshLevelUI();
  }

  void OnEnable()
  {
    RefreshLevelUI();
  }

  // ★★★ 第1组5个按钮的偏移量（X, Y）★★★
  private Vector2[] firstGroupOffsets = new Vector2[]
  {
        new Vector2(-227f,199f),   // 按钮1
        new Vector2(-111f, 318f),    // 按钮2
        new Vector2(87f, 324f),    // 按钮3
        new Vector2(215f, 435f),    // 按钮4
        new Vector2(18f, 540f)       // 按钮5
  };

  public void RefreshLevelUI()
  {
    // print("刷新关卡UI");
    // 刷新总星星显示
    // totalStarsText.text = $"⭐ {SaveManager.Instance.GetTotalStars()}";

    // 清空现有按钮
    foreach (Transform child in contentParent)
    {
      Destroy(child.gameObject);
    }
    levelButtons.Clear();

    if (SaveManager.Instance != null)
    {
      // 获取所有已解锁的关卡
      List<int> unlockedLevels = SaveManager.Instance.GetUnlockedLevels();

      float groupSpacingY = 423f; // 每组之间的Y间距
      // 创建关卡按钮
      for (int i = 1; i <= totalLevels; i++)
      {
        LevelSaveData levelData = SaveManager.Instance.GetLevelData(i);
        GameObject btnObj = Instantiate(levelButtonPrefab, contentParent);
        // 将新Button移到最前面
        btnObj.transform.SetSiblingIndex(0);

        LevelButton btn = btnObj.GetComponent<LevelButton>();
        btn.name = "LevelButton_" + i;
        btn.Setup(levelData, this);
        levelButtons.Add(btn);

        // 设置按钮位置
        RectTransform rectTransform = btnObj.GetComponent<RectTransform>();
        // 根据i计算坐标
        int groupIndex = (i - 1) / 5; // 每行5个
        int indexInGroup = (i - 1) % 5;

        Vector2 baseOffset = firstGroupOffsets[indexInGroup];

        float posX = baseOffset.x;
        float posY = baseOffset.y + groupIndex * groupSpacingY;

        rectTransform.anchoredPosition = new Vector2(posX, posY);

        // 开发使用
        if (!SaveManager.Instance.isLock)
        {
          Transform lockObj = btnObj.transform.Find("Lock");
          lockObj.gameObject.SetActive(false);

          Transform NumberObj = btnObj.transform.Find("Number");
          NumberObj.gameObject.SetActive(true);
          NumberObj.GetComponent<TextMeshProUGUI>().text = i.ToString();
        }
        btnObj.GetComponent<Button>().interactable = true;
      }


      RectTransform contentRect = contentParent.GetComponent<RectTransform>();

      int rows = Mathf.CeilToInt(totalLevels / 3f); // 每行3个
      float rowHeight = 250f; // 行间距
      float buttonHeight = 100f; // 按钮自身高度
      float topPadding = 300f; // 第一行的起始Y偏移（对应你代码里的 +300f）
      float bottomPadding = 50f; // 底部留点余量

      // 计算总高度：顶部padding + 所有行的高度 + 底部padding
      float totalHeight = topPadding + rows * rowHeight + bottomPadding;

      contentRect.sizeDelta = new Vector2(contentRect.sizeDelta.x, totalHeight);
    }

  }

  public void OnLevelClick(int levelNumber)
  {
    LevelSaveData level = SaveManager.Instance.GetLevelData(levelNumber);
    print($"🔓 点击了第 {levelNumber} 关，解锁状态: {level.isUnlocked}, 全局锁定状态: {!SaveManager.Instance.isLock}");
    if (level.isUnlocked || !SaveManager.Instance.isLock)
    {
      // 进入游戏的逻辑
      PrefabsSet.currentLevel = levelNumber;
      SceneManager.LoadScene("Game");
    }
    else if (levelNumber <= SaveManager.Instance.GetUnlockedLevel() + 1)
    {
      // 显示未解锁提示
      print($"🔒 第 {levelNumber} 关未解锁");
      PrefabsSet.currentLevel = levelNumber;
      DialogController.instance.ShowDialog(DialogType.Unlock);
    }
  }

  public void ResetAllProgress()
  {
    SaveManager.Instance.ResetAllProgress();
    RefreshLevelUI();
  }

}