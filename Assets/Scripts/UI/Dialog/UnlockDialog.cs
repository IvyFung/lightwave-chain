
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UnlockDialog : Dialog
{
  private int coin = 500;
  private bool canClick = true;
  public void OnClose()
  {
    if (canClick)
    {
      canClick = false;
      PrefabsSet.currentLevel = SaveManager.Instance.GetUnlockedLevel();
      Close();
    }
    canClick = true;
  }

  public void OnConfirm()
  {
    if (canClick)
    {
      canClick = false;
      if (SaveManager.Instance.GetCoins() >= coin)
      {
        SaveManager.Instance.AddCoins(-coin);
        SaveManager.Instance.UnlockLevel(PrefabsSet.currentLevel);

        Close();
        SceneManager.LoadScene("Game");
      }
      else
      {
        Debug.Log($"TODO: 点击广告按钮，类型：fullscreen。金币不足，无法解锁第{PrefabsSet.currentLevel}关");
        Close();
      }
    }
    canClick = true;
  }
}