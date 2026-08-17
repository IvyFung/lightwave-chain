
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AimDialog : Dialog
{
  public TextMeshProUGUI mirrorCount;
  public TextMeshProUGUI beamCount;

  protected override void Start()
  {
    Level levelData = GameController.Instance.levelData;
    // 目标镜子数不再显示，隐藏镜子行
    if (mirrorCount != null)
      mirrorCount.gameObject.SetActive(false);
    beamCount.text = "发射光束: " + levelData.beamCount.ToString();
  }

  public void OnPlay()
  {
    print("OnPlay");
    Close();
  }
}