
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FailDialog : Dialog
{
  public TextMeshProUGUI mirrorCount;
  public TextMeshProUGUI beamCount;

  protected override void Start()
  {
    // 目标镜子数不再显示，隐藏镜子行
    if (mirrorCount != null)
      mirrorCount.gameObject.SetActive(false);
    beamCount.text = "成功发射光束: " + PrefabsSet.clearanceBeam;
  }

  public void OnReastClick()
  {
    StartCoroutine(ReastClickWithDelay());
  }

  private IEnumerator ReastClickWithDelay()
  {
    LayoutSetup.GridLighthousesStatus();
    GameController.Instance?.ResetGame();

    yield return new WaitForSeconds(0.5f);
    Close();
  }
}