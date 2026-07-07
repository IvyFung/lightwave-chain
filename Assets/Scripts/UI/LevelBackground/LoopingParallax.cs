using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoopingParallax_Vertical : MonoBehaviour
{
  [Header("视差配置")]
  [Tooltip("速度系数 (0-1)，越小移动越慢")]
  public float parallaxSpeed = 0.5f;

  [Tooltip("驱动源（ScrollRect的Content）")]
  public RectTransform drivingSource;

  [Header("背景图配置")]
  [Tooltip("所有背景图块")]
  public RectTransform[] bgPieces;

  private Vector2 startDrivingPos;
  private float[] baseOffsets;
  private float bgHeight;

  void Start()
  {
    // 获取驱动源
    if (drivingSource == null)
    {
      ScrollRect scrollRect = GetComponentInParent<ScrollRect>();
      if (scrollRect != null)
        drivingSource = scrollRect.content;
    }

    if (drivingSource != null)
      startDrivingPos = drivingSource.anchoredPosition;

    // 自动检测图片高度
    if (bgPieces.Length > 0 && bgPieces[0] != null)
    {
      bgHeight = bgPieces[0].rect.height;
    }
    else
    {
      return;
    }

    // ★★★ 记录初始位置作为基础偏移 ★★★
    baseOffsets = new float[bgPieces.Length];
    for (int i = 0; i < bgPieces.Length; i++)
    {
      if (bgPieces[i] == null) continue;

      // 如果有 ScaleY = -1，记住它的翻转状态
      Vector3 localScale = bgPieces[i].localScale;
      bool isFlipped = localScale.y < 0;

      baseOffsets[i] = bgPieces[i].anchoredPosition.y;
    }
  }
  private void Update()
  {
    if (drivingSource != null && bgPieces.Length >= 2)
    {
      if (drivingSource != null)
      {
        // 计算驱动源的移动距离
        Vector2 deltaPos = drivingSource.anchoredPosition - startDrivingPos;
        float targetOffset = deltaPos.y * parallaxSpeed;
        // 更新所有图块位置
        for (int i = 0; i < bgPieces.Length; i++)
        {
          if (bgPieces[i] == null) continue;

          float newY = baseOffsets[i] + targetOffset;
          bgPieces[i].anchoredPosition = new Vector2(0, newY);
        }

        // 循环检测：检测第一张图的位置
        float firstY1 = bgPieces[0].anchoredPosition.y;

        // 往上滑太多：第一张图完全移出底部/
        if (firstY1 < -bgHeight * 1.2f)
        {
          float topmostY = GetTopmostPosition();
          float newY = topmostY + bgHeight;

          bgPieces[0].anchoredPosition = new Vector2(0, newY);
          baseOffsets[0] = newY - targetOffset;

          MoveFirstToLast();
        }

        float lastY = bgPieces[bgPieces.Length - 1].anchoredPosition.y;
        if (lastY > bgHeight * 1.2f)
        {
          float bottommostY = GetBottommostPosition();
          float newY = bottommostY - bgHeight;

          bgPieces[bgPieces.Length - 1].anchoredPosition = new Vector2(0, newY);
          baseOffsets[bgPieces.Length - 1] = newY - targetOffset;

          MoveLastToFirst();
        }
      }
    }
  }
  // ====== 把数组第一个元素移到最后 ====== 
  void MoveFirstToLast()
  {
    if (bgPieces.Length < 2) return;

    // 保存第一个元素
    RectTransform first = bgPieces[0];
    float firstBaseOffset = baseOffsets[0];

    // 所有元素向前移动一位
    for (int i = 0; i < bgPieces.Length - 1; i++)
    {
      bgPieces[i] = bgPieces[i + 1];
      baseOffsets[i] = baseOffsets[i + 1];
    }

    // 把第一个元素放到最后
    bgPieces[bgPieces.Length - 1] = first;
    baseOffsets[bgPieces.Length - 1] = firstBaseOffset;
  }
  // ====== 把数组最后一个元素移到最前 ====== 
  void MoveLastToFirst()
  {
    if (bgPieces.Length < 2) return;

    // 保存最后一个元素
    RectTransform last = bgPieces[bgPieces.Length - 1];
    float lastBaseOffset = baseOffsets[bgPieces.Length - 1];

    // 所有元素向后移动一位
    for (int i = bgPieces.Length - 1; i > 0; i--)
    {
      bgPieces[i] = bgPieces[i - 1];
      baseOffsets[i] = baseOffsets[i - 1];
    }

    // 把最后一个元素放到最前
    bgPieces[0] = last;
    baseOffsets[0] = lastBaseOffset;

  }

  float GetTopmostPosition()
  {
    float maxY = float.MinValue;
    foreach (var piece in bgPieces)
    {
      if (piece != null && piece.anchoredPosition.y > maxY)
        maxY = piece.anchoredPosition.y;
    }
    return maxY;
  }

  float GetBottommostPosition()
  {
    float minY = float.MaxValue;
    foreach (var piece in bgPieces)
    {
      if (piece != null && piece.anchoredPosition.y < minY)
        minY = piece.anchoredPosition.y;
    }
    return minY;
  }
}