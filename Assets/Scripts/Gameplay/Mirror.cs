// Scripts/Gameplay/Mirror.cs
using UnityEngine;
using UnityEngine.UI;

public class Mirror : MonoBehaviour
{
  [Header("镜子属性")]
  public float rotationAngle = 0f;
  // public GameObject mirrorRoot;

  [Header("视觉效果")]
  public Image mirrorImage;
  // public Sprite[] rotationSprites; // 不同角度的精灵图

  private float[] validAngles = { -0f, 45f, 135f };
  private int currentAngleIndex = 0; // 默认0度


  void Awake()
  {
    // 初始化
    InitializeSprites();
  }
  void InitializeSprites()
  {
    // 设置镜子外观
    if (mirrorImage == null)
      mirrorImage = GetComponent<Image>();

    // 设置碰撞器为触发器
    SetTrigger(false);

    // 确保 Layer 是 "Mirror"
    gameObject.layer = LayerMask.NameToLayer("Mirror");
  }
  public void Rotate()
  {
    // 切换到下一个角度
    currentAngleIndex = (currentAngleIndex + 1) % validAngles.Length;
    rotationAngle = validAngles[currentAngleIndex];
    // 应用旋转
    mirrorImage.transform.rotation = Quaternion.Euler(0, 0, rotationAngle);
    // 更新精灵图
    UpdateMirrorSprite();
  }
  // 更新镜子 Sprite
  void UpdateMirrorSprite()
  {
    if (currentAngleIndex > 0)
      SetOpacity(1);
    else
      SetOpacity(0);
  }

  // 设置透明度
  public void SetOpacity(float alpha)
  {
    Color color = mirrorImage.color;
    color.a = Mathf.Clamp01(alpha); // 确保在 0-1 范围内
    mirrorImage.color = color;
    bool isVisible = alpha == 1;

    SetTrigger(isVisible);

    // 设置灵图
    // mirrorImage.sprite = isVisible ?
    //  rotationSprites[0] : rotationSprites[1];

    if (!isVisible)
    {
      currentAngleIndex = 0;
      rotationAngle = validAngles[currentAngleIndex];
      mirrorImage.transform.rotation = Quaternion.Euler(0, 0, rotationAngle);
    }
  }

  // 设置碰撞器为触发器
  public void SetTrigger(bool isTrigger)
  {
    BoxCollider2D col = GetComponent<BoxCollider2D>();
    if (col != null)
    {
      col.isTrigger = isTrigger;
    }
  }
}