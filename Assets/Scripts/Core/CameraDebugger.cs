using UnityEngine;

public class CameraDebugger : MonoBehaviour
{
  void Start()
  {
    Camera cam = Camera.main;
    Debug.Log($"相机模式: {(cam.orthographic ? "正交" : "透视")}");
    Debug.Log($"正交大小: {cam.orthographicSize}");
    Debug.Log($"宽高比: {cam.aspect}");
    Debug.Log($"视野范围: 高度={cam.orthographicSize * 2}, 宽度={cam.orthographicSize * 2 * cam.aspect}");
  }
}