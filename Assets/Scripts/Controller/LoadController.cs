using UnityEngine;

public class LoadController : MonoBehaviour
{

  public static LoadController Instance;
  void Awake()
  {
    if (Instance == null)
      Instance = this;
    else
      Destroy(gameObject);
  }
}