// Scripts/Managers/ButtonManager.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System;

public class BDEluttonManager : MonoBehaviour
{
  public static BDEluttonManager Instance;

  [Header("按钮引用")]
  public Button FireButton;           // 发射按钮
  public Button ResetButton;          // 重置按钮


  [Header("编辑按钮引用")]
  public Button UpdateButton;          // 更新按钮
  public Button LoadButton;          // 加载关卡按钮
  public Button SaveButton;          // 保存按钮

  [Header("按钮状态")]
  public bool isPaused = false;
  public bool isSoundEnabled = true;

  private Dictionary<Button, ButtonState> buttonStates = new Dictionary<Button, ButtonState>();

  // 按钮事件
  public event Action OnFireBeams;
  public event Action OnResetGame;
  public event Action OnUpdateGame;
  public event Action OnLoadGame;
  public event Action OnSaveGame;

  void Awake()
  {
    if (Instance == null)
      Instance = this;
    else
      Destroy(gameObject);
  }

  void Start()
  {
    InitializeButtons();
    RegisterButtonEvents();
  }

  void InitializeButtons()
  {
    // 自动查找按钮（如果没有手动赋值）
    if (FireButton == null)
      FireButton = GameObject.Find("Btn_Fire")?.GetComponent<Button>();
    if (ResetButton == null)
      ResetButton = GameObject.Find("Btn_Reset")?.GetComponent<Button>();
    if (UpdateButton == null)
      UpdateButton = GameObject.Find("Update")?.GetComponent<Button>();
    if (LoadButton == null)
      LoadButton = GameObject.Find("Load")?.GetComponent<Button>();
    if (SaveButton == null)
      SaveButton = GameObject.Find("Save")?.GetComponent<Button>();

    // 初始化按钮状态
    AddButtonState(FireButton);
    AddButtonState(ResetButton);
    AddButtonState(UpdateButton);
    AddButtonState(LoadButton);
    AddButtonState(SaveButton);
  }

  void AddButtonState(Button button)
  {
    if (button != null && !buttonStates.ContainsKey(button))
    {
      buttonStates[button] = new ButtonState
      {
        button = button,
        isInteractable = button.interactable
      };
    }
  }

  void RegisterButtonEvents()
  {
    //   // 发射按钮
    //   if (FireButton != null)
    //     FireButton.onClick.AddListener(() => OnButtonClick(FireButton, OnFireBeams));

    // 重置按钮
    // if (ResetButton != null)
    //   ResetButton.onClick.AddListener(() => OnButtonClick(ResetButton, OnResetGame));

    /* Editor Scene  */
    // 更新按钮
    // if (UpdateButton != null)
    //   UpdateButton.onClick.AddListener(() => OnButtonClick(UpdateButton, OnUpdateGame));

    // 加载关卡按钮
    // if (LoadButton != null)
    //   LoadButton.onClick.AddListener(() => OnButtonClick(LoadButton, OnLoadGame));

    // 保存按钮
    if (SaveButton != null)
      SaveButton.onClick.AddListener(() => OnButtonClick(SaveButton, OnSaveGame));

  }

  void OnButtonClick(Button button, Action action)
  {
    if (button == null || !button.interactable) return;

    // 触发事件
    action?.Invoke();
  }
}

// 按钮状态类
[System.Serializable]
public class ButtonState
{
  public Button button;
  public Color originalColor;
  public bool isInteractable;
}