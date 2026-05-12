using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EscPanel : BasePanel
{
    public Button btnContinue;
    public Button btnSetting;
    public Button btnBackToMenu;
    
    public override void Subscribe()
    {
        btnContinue.onClick.AddListener(() =>
        {
            // 下一次按esc，开启esc面板
            UIMgr.Instance.isEscOpen = true;
            UIMgr.Instance.HidePanel("EscPanel");
        });

        btnSetting.onClick.AddListener(() =>
        {
            UIMgr.Instance.ShowPanel<SettingPanel>(false);
        });
        
        btnBackToMenu.onClick.AddListener(() =>
        {
            UIMgr.Instance.HideAllPanels();
            UIMgr.Instance.ShowPanel<BeginPanel>();
            SceneManager.LoadScene("BeginScene");
        });
    }

    public override void ShowMe()
    {
        base.ShowMe();
        // 显示鼠标指针
        Cursor.visible = true;
        // 取消鼠标锁定在屏幕正中心的效果
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
        _canvasGroup.alpha = 1;
    }

    public override void HideMe(UnityAction callback)
    {
        base.HideMe(callback);
        // 隐藏鼠标指针
        Cursor.visible = false; 
        // 将鼠标锁定在屏幕正中心
        Cursor.lockState = CursorLockMode.Locked;
        Time.timeScale = 1f;
        _canvasGroup.alpha = 0;
        callback?.Invoke();
    }
}
