using UnityEngine;
//using System.Collections;
using UnityEngine.UI;

public class ButtonSoundBgmToggle : ButtonToggle
{

  protected override void Start()
  {
    base.Start();
    IsOn = Sound.instance.IsEnabled();
  }

  public override void OnButtonClick()
  {
    base.OnButtonClick();
    Sound.instance.SetEnabled(IsOn);
  }
}
