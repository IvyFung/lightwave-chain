// Scripts/UI/Lighthouse.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using TMPro;

[RequireComponent(typeof(Button))]
public class Lighthouse : MonoBehaviour
{
  [Header("网格点数据")]
  public string side; // "上", "下", "左", "右"
  public string index; // "A", "B", "C" 等

  [Header("UI组件")]
  public TextMeshProUGUI pointText;
  public TMP_InputField pointInputField;
  public Image backgroundImage;

  public GameObject beamRoot;

  public bool hasBeam = false;//是否有光束在发射
  public Color beamColor;

  [Header("颜色配置")]
  public Color normalColor = new Color(0.2f, 0.2f, 0.3f);
  public Color selectedColor = new Color(0.3f, 0.6f, 0.9f);
  private Button button;

  void Awake()
  {
    button = GetComponent<Button>();

    // 如果没有指定文本组件，自动查找
    if (pointText == null)
      pointText = GetComponentInChildren<TextMeshProUGUI>();
    if (pointInputField == null)
      pointInputField = GetComponentInChildren<TMP_InputField>();

    if (backgroundImage == null)
    {
      backgroundImage = GetComponent<Image>();
      backgroundImage.color = normalColor;
    }
  }

  public void Initialize(string side, string index)
  {
    this.side = side;
    this.index = index;
    transform.name = $"{side}_{index}";
    // 设置显示文本
    if (pointText != null)
    {
      string displayText = index;
      pointText.text = displayText;

    }
    if (pointInputField != null)
    {
      string displayText = index;
      pointInputField.text = index;
    }
  }

  // 通知 Ray 开始计算光路
  public void ShootBeam()
  {
    // 通知管理器进行逻辑计算和绘制
    if (Ray.Instance != null)
    {
      if (hasBeam)
      {
        return;
      }

      // 获取灯塔在屏幕/世界空间的具体位置，作为光束起点
      Vector2 startPos = transform.position;

      // 确定光束初始方向向量
      Vector2 direction = GetBeamDirection(side);

      Ray.Instance.CastBeam(startPos, direction, beamRoot);
    }
  }

  // 简单的闪光效果协程
  private IEnumerator FlashBeamEffect()
  {
    backgroundImage.color = selectedColor;
    yield return new WaitForSeconds(0.1f);
    backgroundImage.color = normalColor;
  }

  // 根据灯塔所在的边，确定光束射入网格的方向
  private Vector2 GetBeamDirection(string side)
  {
    switch (side)
    {
      case "Top": return Vector2.down;   // 从上往下射
      case "Bottom": return Vector2.up;     // 从下往上射
      case "Left": return Vector2.right;  // 从左往右射
      case "Right": return Vector2.left;   // 从右往左射
      default: return Vector2.zero;
    }
  }
}