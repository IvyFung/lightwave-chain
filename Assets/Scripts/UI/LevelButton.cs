using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Game.Data;

public class LevelButton : MonoBehaviour
{
  [Header("UI组件")]
  public TextMeshProUGUI levelNumberText;
  public Image[] starIcons;           // 3个星星图标
  public Image lockIcon;
  public Button button;

  private int levelNumber;
  private LevelController manager;

  public void Setup(LevelSaveData levelData, LevelController selectionManager)
  {
    levelNumber = levelData.levelNumber;
    manager = selectionManager;

    // 设置关卡编号
    levelNumberText.text = levelNumber.ToString();

    // 根据解锁状态设置
    if (levelData.isUnlocked)
    {
      lockIcon.gameObject.SetActive(false);
      levelNumberText.gameObject.SetActive(true);
      button.interactable = true;

      // 设置星星
      for (int i = 0; i < levelData.starCount; i++)
      {
        starIcons[i].gameObject.SetActive(true);
      }
    }
    else
    {
      lockIcon.gameObject.SetActive(true);
      levelNumberText.gameObject.SetActive(false);
      button.interactable = false;

      // 星星置灰
      foreach (var star in starIcons)
      {
        star.gameObject.SetActive(false);
      }
    }

    button.onClick.AddListener(() => manager.OnLevelClick(levelNumber));

  }
}