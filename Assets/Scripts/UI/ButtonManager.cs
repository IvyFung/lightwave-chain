// Scripts/Managers/ButtonController.cs (添加按钮管理)
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
  public void HandleByFile(bool byFile)
  {
    EditorController.Instance?.LoadLevelByName(byFile);
  }

  // public void HandleLoadGame()
  // {
  //   EditorController.Instance?.LoadLevelByName();
  // }

  public void HandlePlayGame()
  {
    print($"当前解锁关卡: {SaveManager.Instance.GetUnlockedLevel()}");
    PrefabsSet.currentLevel = SaveManager.Instance.GetUnlockedLevel();
    SceneManager.LoadScene("Game");
  }
  public void HandleSaveGame()
  {
    EditorController.Instance?.SaveLevel();
  }

  // 发射光线
  public void HandleFireBeams()
  {
    GameController.Instance?.ShootAllBeams();
  }


  // 重置游戏
  public void HandleResetGame()
  {
    GameController.Instance?.ResetGame();
  }

  // 切换场景
  public void HandleScene(string sceneName)
  {
    SceneManager.LoadScene(sceneName);
  }

  // 打开对话框
  public void HandleOpenDialog(string type)
  {
    DialogController.instance.ShowDialog((DialogType)Enum.Parse(typeof(DialogType), type));
  }

  // 打开对话框
  public void HandleAds(string type)
  {
    print("TODO:点击广告按钮，类型：" + type);
  }


  public void ShowHelpPanel()
  {
    // 显示帮助面板
    // ShowMessage("帮助：点击上边和左边点发射光线，放置镜子改变光线方向", Color.white);
  }
}