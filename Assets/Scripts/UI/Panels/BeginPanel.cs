using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BeginPanel : BasePanel
{
    public Button btnStart;
    public Button btnSetting;
    public Button btnAbout;
    public Button btnExit;
    public override void Subscribe()
    {
        btnStart.onClick.AddListener(() =>
        {
            // 隐藏自己
            UIMgr.Instance.HidePanel("BeginPanel");
            var animator = GameObject.Find("BeginMainCamera").GetComponent<Animator>();
            // 播放摄像机动画
            animator.SetBool("IsChooseRole", true);
        });   
        
        btnSetting.onClick.AddListener(() =>
        {
            UIMgr.Instance.ShowPanel<SettingPanel>(false);
        });
        
        btnAbout.onClick.AddListener(() =>
        {
            // UIMgr.Instance.ShowPanel<AboutPanel>();
        });
        
        btnExit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }

    public override void ShowMe()
    {
        base.ShowMe();
        // 显示鼠标指针
        Cursor.visible = true;
        // 取消鼠标锁定在屏幕正中心的效果
        Cursor.lockState = CursorLockMode.None; 
    }
}
