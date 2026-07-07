//using System.Collections;
//using System.Collections.Generic;
using UnityEngine;

public class PrefabsSet
{
  public static int currentLevel
  {
    get { return PlayerPrefs.GetInt("currentLevel"); }
    set { PlayerPrefs.SetInt("currentLevel", value); }
  }

  /* 游戏加载进度条 */
  public static int progress
  {
    get { return PlayerPrefs.GetInt("progress"); }
    set { PlayerPrefs.SetInt("progress", value); }
  }


  /* 通关数据 */
  public static string clearanceBeam
  {
    get { return PlayerPrefs.GetString("clearanceBeam"); }
    set { PlayerPrefs.SetString("clearanceBeam", value); }
  }
  public static string clearanceMirror
  {
    get { return PlayerPrefs.GetString("clearanceMirror"); }
    set { PlayerPrefs.SetString("clearanceMirror", value); }
  }


}
