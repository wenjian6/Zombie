
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryPanel : BasePanel
{
    public Button btnContinue;
    public Text txtHeroName;
    
    public override void Subscribe()
    {
        txtHeroName.text = DataMgr.Instance.playerInfo.name;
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
        StartCoroutine(WaitForAwhile(2f));
    }

    public override void HideMe(UnityAction callback)
    {
        base.HideMe(callback);
        Time.timeScale = 1f;
    }
    
    private IEnumerator WaitForAwhile(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        Time.timeScale = 0f;
    }
}