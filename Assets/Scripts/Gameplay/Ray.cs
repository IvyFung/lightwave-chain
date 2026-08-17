using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Linq; // 需要引入 LINQ 用于方便的操作
using System.Collections;

public class Ray : MonoBehaviour
{
  public static Ray Instance;

  [Header("光束设置")]
  public GameObject RayPrefab; // 光束线段预制体
  public float beamWidth = 5f;         // 光束宽度
  public List<Color> beamColors = new List<Color>();// 添加可选的光束颜色池
  private List<Color> usedColors = new List<Color>();

  [Header("光束动画设置")]
  public float beamAnimationDuration = 0.5f; // 每个灯塔光束动画持续的秒数
  public float directionChangeDelay = 0.2f;  // 方向切换之间的额外间隔

  [Header("动画设置")]
  public float drawSpeed = 20f; // 绘制速度：每秒绘制多少个单位长度（或者每段延迟时间）
  public float segmentDelay = 0.05f; // 每段线段之间的延迟时间（秒），越小越快

  // 存储当前活跃的光束根对象，以便清理
  private List<GameObject> activeBeamRoots = new List<GameObject>();
  // 【修改】使用字典或列表来存储光束对象及其对应的路径点
  // Key: Beam GameObject, Value: Path Points
  private Dictionary<GameObject, List<Vector2>> activeBeamPaths = new Dictionary<GameObject, List<Vector2>>();
  // 【新增】存储正在动画中的光束协程，以便在清除时停止动画
  private Dictionary<GameObject, Coroutine> activeBeamCoroutines = new Dictionary<GameObject, Coroutine>();

  private float stepSizeX;
  private float stepSizeY;

  void Awake()
  {
    if (Instance == null)
      Instance = this;
    else
      Destroy(gameObject);

  }

  // 清理所有旧光束
  public void ClearBeams()
  {
    // 停止所有正在进行的动画协程
    foreach (var kvp in activeBeamCoroutines)
    {
      if (kvp.Value != null)
        StopCoroutine(kvp.Value);
    }
    activeBeamCoroutines.Clear();

    foreach (GameObject beam in activeBeamPaths.Keys.ToList()) // 使用 ToList 避免集合修改异常
    {
      if (beam != null) RemoveBeam(beam);
    }
    activeBeamPaths.Clear();

    RestoreColorPool();
  }

  private void RestoreColorPool()
  {
    foreach (Color color in usedColors)
    {
      if (!beamColors.Contains(color))
      {
        beamColors.Add(color);
      }
    }
    usedColors.Clear();
  }
  // 移除光束
  private void RemoveBeam(GameObject beamRoot)
  {
    if (beamRoot == null) return;

    // 停止该光束的动画
    if (activeBeamCoroutines.ContainsKey(beamRoot))
    {
      if (activeBeamCoroutines[beamRoot] != null)
        StopCoroutine(activeBeamCoroutines[beamRoot]);
      activeBeamCoroutines.Remove(beamRoot);
    }
    // 【新增】辅助方法：移除光束路径记录
    // print("移除光束路径记录:" + activeBeamPaths.ContainsKey(beamRoot));
    if (activeBeamPaths.ContainsKey(beamRoot))
    {
      activeBeamPaths.Remove(beamRoot);
    }
    // 销毁所有子物体（光束线段）
    for (int i = beamRoot.transform.childCount - 1; i >= 0; i--)
    {
      Transform child = beamRoot.transform.GetChild(i);
      if (child != null)
      {
        Destroy(child.gameObject);
      }
    }
  }

  // 发射一束光
  public void CastBeam(Vector2 startPos, Vector2 direction, GameObject currentBeamRoot)
  {
    stepSizeX = GameController.Instance.Bounds.stepSizeX;
    stepSizeY = GameController.Instance.Bounds.stepSizeY;

    List<Vector2> pathPoints = new List<Vector2>();
    // 位移起点，初始位置在格子避免与格子中心边碰撞到
    startPos = startPos + direction.normalized * 25.5f;
    pathPoints.Add(startPos);

    Vector2 currentPos = startPos;
    Vector2 currentDir = direction.normalized;
    // 计算路径点
    pathPoints = SetPoints(pathPoints, currentPos, currentDir);

    // 绘制光束（带动画）
    Color randomColor = GetUniqueRandomColorFromPool();

    // 【修改】启动动画协程，而不是直接绘制
    Coroutine drawCoroutine = StartCoroutine(DrawBeamPathAnimated(pathPoints, randomColor, currentBeamRoot));

    // 记录协程以便管理
    if (activeBeamCoroutines.ContainsKey(currentBeamRoot))
    {
      StopCoroutine(activeBeamCoroutines[currentBeamRoot]);
    }
    activeBeamCoroutines[currentBeamRoot] = drawCoroutine;


    // 即时检测是否与现有光束相交
    GameObject intersectedBeam = GetIntersectingBeam(pathPoints);
    if (intersectedBeam != null)
    {
      // 如果发生相交，清除相交的旧光束,启动延迟销毁协程
      StartCoroutine(DestroyBeamsWithDelay(intersectedBeam, currentBeamRoot));
      return;
    }

    // 检查灯塔是否一致:不一致，清除光束
    if (!IsSameLighthouse(pathPoints[0], pathPoints[pathPoints.Count - 1]))
    {
      StartCoroutine(DestroyBeamsWithDelay(currentBeamRoot, null));
      return;
    }
    // 记录当前光束的路径，以便后续进行相交检测
    if (!activeBeamPaths.ContainsKey(currentBeamRoot))
    {
      activeBeamPaths.Add(currentBeamRoot, new List<Vector2>(pathPoints));
    }
  }

  // 【新增】带动画的光束绘制协程
  private IEnumerator DrawBeamPathAnimated(List<Vector2> points, Color color, GameObject currentBeamRoot)
  {
    if (points.Count < 2) yield break;

    RectTransform rootRect = currentBeamRoot.GetComponent<RectTransform>();
    if (rootRect == null) yield break;

    for (int i = 0; i < points.Count - 1; i++)
    {
      if (GameController.Instance.isGame == false) yield break;

      Vector2 startWorld = points[i];
      Vector2 endWorld = points[i + 1];

      // 实例化并设置线段
      InstantiateAndSetupSegment(startWorld, endWorld, color, currentBeamRoot);

      // 等待一段时间，产生“慢慢画出”的效果
      yield return new WaitForSeconds(segmentDelay);
    }
  }

  // 【新增】辅助方法：实例化并设置单个线段
  private void InstantiateAndSetupSegment(Vector2 startWorld, Vector2 endWorld, Color color, GameObject currentBeamRoot)
  {
    Vector2 midWorld = (startWorld + endWorld) / 2f;
    float distance = Vector2.Distance(startWorld, endWorld);

    GameObject RayObj = Instantiate(RayPrefab, currentBeamRoot.transform);

    RectTransform rectTrans = RayObj.GetComponent<RectTransform>();
    Image img = RayObj.GetComponent<Image>();

    if (img == null || rectTrans == null) return;

    img.color = color;
    img.raycastTarget = false;

    Vector3 localMid = currentBeamRoot.transform.InverseTransformPoint(new Vector3(midWorld.x, midWorld.y, 0));

    rectTrans.anchorMin = new Vector2(0.5f, 0.5f);
    rectTrans.anchorMax = new Vector2(0.5f, 0.5f);
    rectTrans.pivot = new Vector2(0.5f, 0.5f);
    rectTrans.localPosition = localMid;

    rectTrans.sizeDelta = new Vector2(distance, beamWidth);

    float angle = Mathf.Atan2(endWorld.y - startWorld.y, endWorld.x - startWorld.x) * Mathf.Rad2Deg;
    rectTrans.localRotation = Quaternion.Euler(0, 0, angle);
    // 可选：添加一个简单的淡入效果
    // img.color = new Color(color.r, color.g, color.b, 0);
    // StartCoroutine(FadeIn(img, color));
  }

  // 可选：淡入效果协程
  private IEnumerator FadeIn(Image img, Color targetColor)
  {
    float duration = 0.2f;
    float elapsed = 0f;
    while (elapsed < duration)
    {
      elapsed += Time.deltaTime;
      float alpha = Mathf.Clamp01(elapsed / duration);
      img.color = new Color(targetColor.r, targetColor.g, targetColor.b, alpha);
      yield return null;
    }
    img.color = targetColor;
  }
  // 设置光束点坐标
  private List<Vector2> SetPoints(List<Vector2> pathPoints, Vector2 currentPos, Vector2 currentDir)
  {

    // 防止死循环的最大步数
    int maxSteps = 50;
    float stepSize = 500f; // 假设每一步跨越一个格子中心或边界

    for (int i = 0; i < maxSteps; i++)
    {
      if (Mathf.Abs(currentDir.x) >= Mathf.Abs(currentDir.y))
        stepSize = stepSizeX;
      else
        stepSize = stepSizeY;

      //  计算下一个潜在位置
      Vector2 nextPos = currentPos + currentDir * stepSize;
      // 添加镜子碰撞检测逻辑
      MirrorHit hit = MirrorCheckForHit(currentPos, nextPos);
      if (hit.hit)
      {
        pathPoints.Add(hit.point);
        // 如果碰到镜子，添加镜子位置到路径，并改变方向
        currentDir = ReflectDirection(currentDir, hit.angle);
        currentPos = hit.point;
      }
      else
      {
        // 检查是否出界
        if (IsOutOfBounds(nextPos))
        {
          // 计算出界交点并添加
          Vector2 boundaryPoint = GetBoundaryIntersection(currentPos, currentDir);
          pathPoints.Add(boundaryPoint);
          break;
        }

        currentPos = nextPos;
      }

    }
    return pathPoints;
  }
  // 镜子碰撞检测
  private MirrorHit MirrorCheckForHit(Vector2 start, Vector2 end)
  {
    Physics2D.SyncTransforms(); // 【新增】强制同步物理变换

    // 遍历所有存在的镜子
    if (GameController.Instance == null || GameController.Instance.mirrorContainer == null)
      return new MirrorHit { hit = false };

    int layerMask = LayerMask.GetMask("Mirror");
    // 调试：确认 LayerMask 是否有效
    if (layerMask == 0)
    {
      Debug.LogError($"[Ray] Layer Mirror does not exist! Please add it in Project Settings > Tags and Layers.");
      return new MirrorHit { hit = false };
    }

    // 【优化】使用 LinecastAll 获取射线路径上所有的碰撞体
    RaycastHit2D[] hits = Physics2D.LinecastAll(start, end, layerMask);

    // TEST： 调试绘制射线，查看是否命中镜子
    // Debug.DrawLine(start, end, Color.red, 5f);

    // 遍历所有命中的物体，寻找第一个有效的镜子
    foreach (RaycastHit2D hit in hits)
    {
      // 忽略距离起点过近的碰撞（防止检测到自身或起点处的物体）
      if (hit.distance < 0.01f) continue;

      // 获取碰撞体上的 BoxCollider2D
      BoxCollider2D boxCollider = hit.collider.GetComponent<BoxCollider2D>();

      // 核心逻辑：只接受 isTrigger 为 true 的镜子
      // collider 不存在，或者不是 Trigger，则视为“穿透”，继续检查下一个
      if (boxCollider == null || !boxCollider.isTrigger)
      {
        // print($"跳过无效刚体 {hit.collider.name} (IsTrigger: {boxCollider?.isTrigger})");
        continue;
      }

      Transform parentTransform = hit.transform; // 或某个 GameObject 的 transform
      // 通过名称查找子物体
      Transform childTransform = parentTransform.Find("Image");
      float angleFloat = childTransform.eulerAngles.z;
      int angle1 = Mathf.RoundToInt(angleFloat);

      float angleFloat2 = hit.transform.rotation.eulerAngles.z;
      int angle2 = Mathf.RoundToInt(angleFloat2);

      // 4. 找到第一个有效的 Trigger 镜子，返回结果
      return new MirrorHit
      {
        hit = true,
        point = hit.point,
        angle = angle1 - angle2
      };
    }

    // 如果遍历完所有碰撞体都没有找到有效的 Trigger 镜子，则返回未命中
    return new MirrorHit { hit = false };
  }

  // 根据镜子旋转计算反射向量
  private Vector2 ReflectDirection(Vector2 incoming, int angle)
  {
    // int angle = Mathf.RoundToInt(rotation.eulerAngles.z);
    // 镜子是 "/45" 型
    if (angle == 0) incoming = new Vector2(incoming.y, incoming.x);
    // 镜子是 "\135" 型
    else incoming = new Vector2(-incoming.y, -incoming.x);
    return incoming;
  }
  // 检测是否出界
  private bool IsOutOfBounds(Vector2 pos)
  {

    if (GameController.Instance == null) return false;

    var bounds = GameController.Instance.Bounds;
    float epsilon = 0.1f;

    if (pos.x < bounds.minX - epsilon || pos.x > bounds.maxX + epsilon ||
        pos.y < bounds.minY - epsilon || pos.y > bounds.maxY + epsilon)
    {
      return true;
    }
    return false;
  }
  // 边界交点计算 
  private Vector2 GetBoundaryIntersection(Vector2 start, Vector2 dir)
  {
    if (GameController.Instance == null) return start;

    var bounds = GameController.Instance.Bounds;

    float minT = float.MaxValue;

    // 检查 X 边界
    if (dir.x != 0)
    {
      float tLeft = (bounds.minX - start.x) / dir.x;
      float tRight = (bounds.maxX - start.x) / dir.x;

      if (tLeft > 0.001f) minT = Mathf.Min(minT, tLeft);
      if (tRight > 0.001f) minT = Mathf.Min(minT, tRight);
    }

    // 检查 Y 边界
    if (dir.y != 0)
    {
      float tBottom = (bounds.minY - start.y) / dir.y;
      float tTop = (bounds.maxY - start.y) / dir.y;

      if (tBottom > 0.001f) minT = Mathf.Min(minT, tBottom);
      if (tTop > 0.001f) minT = Mathf.Min(minT, tTop);
    }

    if (minT < float.MaxValue)
    {
      return start + dir * minT;
    }

    return start + dir * 10000f;
  }
  //选择一个颜色
  private Color GetUniqueRandomColorFromPool()
  {
    if (beamColors.Count == 0)
    {
      if (usedColors.Count > 0)
      {
        RestoreColorPool();
      }
      else
      {
        Debug.LogWarning("颜色池已用完！");
        return Color.white;
      }
    }

    int index = Random.Range(0, beamColors.Count);
    Color chosenColor = beamColors[index];

    // 移动已使用的颜色
    beamColors.RemoveAt(index);
    usedColors.Add(chosenColor);

    return chosenColor;
  }
  // 【新增】协程：延迟销毁光束
  private IEnumerator DestroyBeamsWithDelay(GameObject beam1, GameObject beam2)
  {
    yield return new WaitForSeconds(directionChangeDelay);

    if (beam1 != null) RemoveBeam(beam1);
    if (beam2 != null) RemoveBeam(beam2);
  }

  // 【新增】辅助方法：检测新路径是否与任何现有路径相交，返回相交的光束对象
  private GameObject GetIntersectingBeam(List<Vector2> newPath)
  {
    foreach (var kvp in activeBeamPaths)
    {
      GameObject existingBeam = kvp.Key;
      List<Vector2> existingPath = kvp.Value;

      // 如果旧光束已经被标记销毁（虽然字典里还在，但对象可能为null），跳过
      if (existingBeam == null) continue;

      if (DoPathsIntersect(newPath, existingPath))
      {
        return existingBeam;
      }
    }
    return null;
  }
  // 【新增】判断两条路径（线段集合）是否相交
  private bool DoPathsIntersect(List<Vector2> pathA, List<Vector2> pathB)
  {
    for (int i = 0; i < pathA.Count - 1; i++)
    {
      Vector2 a1 = pathA[i];
      Vector2 a2 = pathA[i + 1];

      for (int j = 0; j < pathB.Count - 1; j++)
      {
        Vector2 b1 = pathB[j];
        Vector2 b2 = pathB[j + 1];

        if (LineSegmentsIntersect(a1, a2, b1, b2))
        {
          // 使用 HashSet 避免重复清除
          HashSet<Vector2> positions = new HashSet<Vector2> { a1, a2, b1, b2 };
          foreach (Vector2 pos in positions)
          {
            Lighthouse lighthouse = FindLighthouseByPosition(pos);
            if (lighthouse != null)
            {
              lighthouse.hasBeam = false;
            }
          }
          return true;
        }
      }
    }
    return false;
  }

  // 【新增】判断两个线段是否相交
  private bool LineSegmentsIntersect(Vector2 a1, Vector2 a2, Vector2 b1, Vector2 b2)
  {
    float d = (a2.x - a1.x) * (b2.y - b1.y) - (a2.y - a1.y) * (b2.x - b1.x);
    if (d == 0) return false; // 平行或共线

    float u = ((b1.x - a1.x) * (b2.y - b1.y) - (b1.y - a1.y) * (b2.x - b1.x)) / d;
    float v = ((b1.x - a1.x) * (a2.y - a1.y) - (b1.y - a1.y) * (a2.x - a1.x)) / d;

    float epsilon = 0.001f;
    if (u >= -epsilon && u <= 1 + epsilon && v >= -epsilon && v <= 1 + epsilon)
    {
      return true;
    }
    return false;
  }


  // 根据世界坐标查找查找对应的 Lighthouse灯塔
  private Lighthouse FindLighthouseByPosition(Vector2 worldPos)
  {
    if (GameController.Instance == null || GameController.Instance.lighthouses == null)
      return null;

    // 遍历所有灯塔，寻找距离最近的灯塔
    // 注意：如果灯塔很多，建议使用空间划分优化，这里使用简单遍历
    float minDistance = float.MaxValue;
    Lighthouse closestLighthouse = null;

    foreach (var point in GameController.Instance.lighthouses)
    {
      if (point == null) continue;
      float dist = Vector2.Distance(worldPos, point.transform.position);
      // 假设灯塔间距较大，设置一个较小的阈值，或者直接取最小值 
      if (dist < minDistance)
      {
        minDistance = dist;
        closestLighthouse = point;
      }
    }

    // 如果最近距离小于某个阈值（例如格子大小的一半），则认为找到了
    if (closestLighthouse != null && minDistance < 80) // 阈值根据实际灯塔大小调整
    {
      return closestLighthouse;
    }
    return null;
  }
  // 判断灯塔是否一致
  private bool IsSameLighthouse(Vector2 point1, Vector2 point2)
  {
    Vector2 beamStart = point1;
    Vector2 beamEnd = point2;

    Lighthouse startLighthouse = FindLighthouseByPosition(beamStart);
    Lighthouse endLighthouse = FindLighthouseByPosition(beamEnd);

    if (startLighthouse != null && endLighthouse != null)
    {
      // 假设 Lighthouse 中有 public string index; 字段
      if (startLighthouse.index == endLighthouse.index)
      {
        startLighthouse.hasBeam = true;
        endLighthouse.hasBeam = true;
        return true;
      }
      else
      {
        return false;
      }
    }
    return false;
  }
  // 使用 Sprite 拼接绘制光束路径
  private void DrawBeamPathWithSprites(List<Vector2> points, Color color, GameObject currentBeamRoot)
  {
    if (points.Count < 2) return;

    RectTransform rootRect = currentBeamRoot.GetComponent<RectTransform>();
    if (rootRect == null)
    {
      Debug.LogError("currentBeamRoot 缺少 RectTransform 组件");
      return;
    }

    // 获取根物体的半宽，用于偏移计算
    float halfRootWidth = rootRect.rect.width / 2f;

    for (int i = 0; i < points.Count - 1; i++)
    {
      if (GameController.Instance.isGame == false) return;
      Vector2 startWorld = points[i];
      Vector2 endWorld = points[i + 1];
      Vector2 midWorld = (startWorld + endWorld) / 2f;
      float distance = Vector2.Distance(startWorld, endWorld);

      // 实例化
      GameObject RayObj = Instantiate(RayPrefab, currentBeamRoot.transform);
      // activeBeamRoots.Add(RayObj);

      RectTransform rectTrans = RayObj.GetComponent<RectTransform>();
      Image img = RayObj.GetComponent<Image>();

      if (img == null || rectTrans == null)
      {
        Debug.LogError("预制体缺少 RectTransform 或 Image 组件");
        continue;
      }

      // 设置颜色
      img.color = color;
      img.raycastTarget = false;

      // 将世界坐标中点转换为局部坐标
      Vector3 localMid = currentBeamRoot.transform.InverseTransformPoint(new Vector3(midWorld.x, midWorld.y, 0));

      // 设置锚点和轴心
      rectTrans.anchorMin = new Vector2(0.5f, 0.5f);
      rectTrans.anchorMax = new Vector2(0.5f, 0.5f);
      rectTrans.pivot = new Vector2(0.5f, 0.5f);

      // 应用修正后的局部位置
      rectTrans.localPosition = localMid;

      // 设置大小和旋转
      rectTrans.sizeDelta = new Vector2(distance, beamWidth);

      // 自动计算角度
      float angle = Mathf.Atan2(endWorld.y - startWorld.y, endWorld.x - startWorld.x) * Mathf.Rad2Deg;
      rectTrans.localRotation = Quaternion.Euler(0, 0, angle);
    }
  }
  struct MirrorHit
  {
    public bool hit;
    public Vector2 point;
    public int angle;
  }

  // 获取所有活跃光束的路径
  public int GetActiveBeamPaths()
  {
    return activeBeamPaths.Count;
  }
}
