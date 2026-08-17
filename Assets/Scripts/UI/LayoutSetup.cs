using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System;
public class LayoutSetup
{
  /* 镜子容器布局 */
  public static void MirrorContainer()
  {
    GameController Instance = GameController.Instance;
    if (Instance.lighthouseContainers != null)
    {
      float cellSize = Instance.cellSize;
      int gridSize = Instance.gridSize;
      Transform mirrorContainer = Instance.mirrorContainer;
      if (mirrorContainer == null) return;

      Vector2 size = mirrorContainer.GetComponent<RectTransform>().rect.size;

      GridLayoutGroup layout = mirrorContainer.transform.GetComponent<GridLayoutGroup>();
      if (layout != null)
      {
        layout.spacing = new Vector2((size.x - cellSize * gridSize) / gridSize, (size.y - cellSize * gridSize) / gridSize);
      }
    }

    PrefabsSet.progress++;
  }
  public static void ClearMirrors()
  {
    GameController Instance = GameController.Instance;
    if (Instance.lighthouseContainers != null)
    {
      Transform mirrorContainer = Instance.mirrorContainer;
      for (int i = mirrorContainer.transform.childCount - 1; i >= 0; i--)
      {
        Transform child = mirrorContainer.transform.GetChild(i);
        if (child != null)
        {
          GameObject.Destroy(child.gameObject);
        }
      }
      Instance.intersections = new Dictionary<string, Transform>();
    }
  }
  public static void MirrorStatus()
  {
    GameController Instance = GameController.Instance;
    if (Instance.lighthouseContainers != null)
    {
      // 遍历所有存储的交汇点
      foreach (var pair in Instance.intersections)
      {
        Transform mirrorTransform = pair.Value;

        if (mirrorTransform != null)
        {
          // 尝试在当前物体上获取 Mirror 组件
          Mirror mirrorScript = mirrorTransform.GetComponent<Mirror>();

          // 如果当前物体没有，尝试在子物体中查找（取决于你的预制体结构）
          if (mirrorScript == null)
          {
            mirrorScript = mirrorTransform.GetComponentInChildren<Mirror>();
          }

          // 如果找到了 Mirror 脚本，则重置透明度
          if (mirrorScript != null)
          {
            mirrorScript.SetOpacity(0);
          }
          else
          {
            Debug.LogWarning($"在交汇点 {pair.Key} 上未找到 Mirror 组件");
          }
        }
      }
    }
  }

  /* 灯塔容器布局 */
  public static void LighthouseContainers()
  {
    GameController Instance = GameController.Instance;
    if (Instance.lighthouseContainers != null)
    {
      float cellSize = Instance.cellSize;
      int gridSize = Instance.gridSize;
      Transform[] lighthouseContainers = Instance.lighthouseContainers;

      foreach (var lighthouse in lighthouseContainers)
      {
        if (lighthouse == null) continue;
        Vector2 size = lighthouse.GetComponent<RectTransform>().rect.size;
        GridLayoutGroup layout = lighthouse.transform.GetComponent<GridLayoutGroup>();
        if (layout == null) continue;

        if (layout.startAxis == GridLayoutGroup.Axis.Horizontal)
        {
          layout.spacing = new Vector2((size.x - cellSize * gridSize) / gridSize, 0);
        }
        else if (layout.startAxis == GridLayoutGroup.Axis.Vertical)
        {
          layout.spacing = new Vector2(0, (size.y - cellSize * gridSize) / gridSize);
        }
      }
    }

    PrefabsSet.progress++;
  }
  public static void ClearLighthouses()
  {
    GameController Instance = GameController.Instance;
    if (Instance.lighthouseContainers != null)
    {
      Transform[] lighthouseContainers = Instance.lighthouseContainers;
      foreach (var lighthouse in lighthouseContainers)
      {
        for (int i = lighthouse.transform.childCount - 1; i >= 0; i--)
        {
          Transform child = lighthouse.transform.GetChild(i);
          if (child != null)
          {
            GameObject.Destroy(child.gameObject);
          }
        }
      }

      Instance.lighthouses = new List<Lighthouse>();
    }
  }
  public static void GridLighthousesStatus()
  {
    GameController Instance = GameController.Instance;
    if (Instance.lighthouseContainers != null)
    {
      Transform[] lighthouseContainers = Instance.lighthouseContainers;
      foreach (var lighthouse in lighthouseContainers)
      {
        for (int i = lighthouse.transform.childCount - 1; i >= 0; i--)
        {
          Transform child = lighthouse.transform.GetChild(i);
          if (child != null)
          {
            child.GetComponent<Lighthouse>().hasBeam = false;
          }
        }
      }
    }
  }



  /* 网格线容器布局 */
  public static void GridLinesContainers()
  {
    GameController Instance = GameController.Instance;
    if (Instance.lighthouseContainers != null)
    {
      if (Instance.gridLinesContainers != null)
      {
        float cellSize = Instance.cellSize;
        int gridSize = Instance.gridSize;
        Transform[] gridLinesContainers = Instance.gridLinesContainers;

        foreach (var gridLine in gridLinesContainers)
        {
          if (gridLine == null) continue;
          Vector2 size = gridLine.GetComponent<RectTransform>().rect.size;
          GridLayoutGroup layout = gridLine.transform.GetComponent<GridLayoutGroup>();
          if (layout == null) continue;

          if (layout.startAxis == GridLayoutGroup.Axis.Horizontal)
          {
            layout.spacing = new Vector2((size.x - cellSize * gridSize) / gridSize, 0);
          }
          else if (layout.startAxis == GridLayoutGroup.Axis.Vertical)
          {
            layout.spacing = new Vector2(0, (size.y - cellSize * gridSize) / gridSize);
          }
        }
      }
    }
    PrefabsSet.progress++;
  }
  public static void ClearGridLines()
  {
    GameController Instance = GameController.Instance;
    if (Instance.lighthouseContainers != null)
    {
      Transform[] gridLinesContainers = Instance.gridLinesContainers;
      foreach (var gridLine in gridLinesContainers)
      {
        for (int i = gridLine.transform.childCount - 1; i >= 0; i--)
        {
          Transform child = gridLine.transform.GetChild(i);
          if (child != null)
          {
            GameObject.Destroy(child.gameObject);
          }
        }
      }
    }
  }
  public static void GridLinesStatus(bool hide)
  {
    GameController Instance = GameController.Instance;
    if (Instance.gridLinesContainers != null)
    {
      Instance.gridLinesContainers[0].gameObject.SetActive(hide);
      Instance.gridLinesContainers[1].gameObject.SetActive(hide);
    }
  }
}
