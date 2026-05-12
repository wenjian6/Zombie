using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LosePanel : BasePanel
{
    public Text txtLose;
    public Button btnContinue;
    private Coroutine _delayPauseCoroutine;
    public override void Subscribe()
    {
        btnContinue.onClick.AddListener(() =>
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
        // 取消将鼠标锁定在屏幕正中心的效果
        Cursor.lockState = CursorLockMode.None;
        if (_delayPauseCoroutine is not null)
        {
            StopCoroutine(_delayPauseCoroutine);
        }
        _delayPauseCoroutine = StartCoroutine(WaitForAwhile(2f));
    }

    public override void HideMe(UnityAction callback)
    {
        base.HideMe(callback);
        if (_delayPauseCoroutine is not null)
        {
            StopCoroutine(_delayPauseCoroutine);
            _delayPauseCoroutine = null;
        }
        Time.timeScale = 1f;
    }
    
    private IEnumerator WaitForAwhile(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        Time.timeScale = 0f;
    }
}
