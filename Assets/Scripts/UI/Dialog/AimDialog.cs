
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
    mirrorCount.text = "使用镜子: " + levelData.mirrorCount.ToString();
    beamCount.text = "发射光束: " + levelData.beamCount.ToString();
  }

  public void OnPlay()
  {
    print("OnPlay");
    Close();
  }
}