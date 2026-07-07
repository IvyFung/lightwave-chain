using UnityEngine;
using System.Collections.Generic;

using TMPro;
using UnityEngine.UI;

[System.Serializable]
public class Utils
{
  public static int getInt(string text)
  {

    int number = 0;
    if (text == null) return number;

    string rawText = text;

    System.Text.StringBuilder sb = new System.Text.StringBuilder();
    foreach (char c in rawText)
    {
      if (char.IsDigit(c)) // 只保留数字字符
      {
        sb.Append(c);
      }
    }
    string cleanText = sb.ToString();

    if (string.IsNullOrEmpty(cleanText))
    {
      // print("Grid size contains no valid digits.");
      return number;
    }


    // 现在尝试转换清洗后的字符串
    if (int.TryParse(cleanText, out number))
    {
      return number;
    }

    return number;
  }

  public static TextMeshProUGUI getInputText(TMP_InputField InputField)
  {
    TextMeshProUGUI Text = InputField.GetComponent<TextMeshProUGUI>();
    return Text;
  }
}