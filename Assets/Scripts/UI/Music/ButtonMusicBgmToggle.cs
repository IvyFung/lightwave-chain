using UnityEngine;
//using System.Collections;
using UnityEngine.UI;

public class ButtonMusicBgmToggle : ButtonToggle
{

  protected override void Start()
  {
    base.Start();
    IsOn = Music.instance.IsEnabled();
  }

  public override void OnButtonClick()
  {
    base.OnButtonClick();
    Music.instance.SetEnabled(IsOn,true);
  }
}
