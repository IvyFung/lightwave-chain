
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinDialog : Dialog
{
  public GameObject[] stars;
  public TextMeshProUGUI levelName;
  public Image coinImage;

  protected override void Start()
  {
    levelName.text = "Level " + PrefabsSet.currentLevel + " solved";
  }


  public void OnNextClick()
  {
    StartCoroutine(NextLevelWithDelay());
  }
  private IEnumerator NextLevelWithDelay()
  {
    PrefabsSet.currentLevel++;

    LayoutSetup.GridLinesStatus(true);
    GameController.Instance?.ClearLevel();

    yield return new WaitForSeconds(0.5f);
    GameController.Instance?.StartGame();
    Close();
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