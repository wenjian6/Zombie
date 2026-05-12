using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GamePanel : BasePanel
{
    private int _statueNum = 4; // 雕像数量
    [SerializeField] private CanvasGroup canvasGroupImgKill; // imgKill的物体上挂载的CanvasGroup组件，用于控制该UI的淡入淡出
    [SerializeField] private Animator animatorImgKill;
    [SerializeField] private float imgHurtFadeSpeed = 1f;
    private Coroutine _coroutine;
    public Text txtStatueNum;
    public Image imgHurt;
    public Text txtRemainingTime;
    private RoleBlood _roleBlood;
    
    public override void Awake()
    {
        base.Awake();
        _roleBlood = GetComponentInChildren<RoleBlood>();
    }

    public override void Subscribe()
    {
        // 杀敌事件——播放击杀提示动画
        EventBus.OnkillEnemy += KillEnemy;
        // 雕像死亡事件
        EventBus.OnStatueDead += StatueDead;
        // 角色受伤事件
        EventBus.OnRoleHurt += ShowImgHurt;
        // 角色血条更新事件
        EventBus.OnRoleHealhUpdate += RoleHealthUpdate;
        // 时间更新事件
        EventBus.OnTimeUpdate += TimeUpdate;
        // 时间耗尽事件
        EventBus.OnTimeRunsOut += TimeRunsOut;
    }

    private void KillEnemy()
    {
        canvasGroupImgKill.alpha = 1;
        animatorImgKill.SetTrigger("Show");
    }

    private void StatueDead()
    {
        _statueNum = Mathf.Max(_statueNum - 1, 0);
        txtStatueNum.text = _statueNum.ToString();
        if (_statueNum <= 0)
        {
            UIMgr.Instance.ShowPanel<VictoryPanel>();
        }
    }

    private void ShowImgHurt()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
        }
        _coroutine = StartCoroutine(ImgHurtShowAndFade());
    }

    private void RoleHealthUpdate(int maxHealth, int currentHealth)
    {
        _roleBlood.TriggerOnHpChange(maxHealth, currentHealth);
    }

    private void TimeUpdate(int time)
    {
        txtRemainingTime.text = time.ToString();
    }

    private void TimeRunsOut()
    {
        var losePanel = UIMgr.Instance.ShowPanel<LosePanel>();
        losePanel.txtLose.text = "时间耗尽，世界被恶魔吞噬...";
    }

    private IEnumerator ImgHurtShowAndFade()
    {
        var tempColor = imgHurt.color;
        tempColor.a = 90f/255f;
        imgHurt.color = tempColor;
        yield return new WaitForSeconds(0.1f);
        while (imgHurt.color.a > 0)
        {
            tempColor.a = Mathf.MoveTowards(imgHurt.color.a, 0, imgHurtFadeSpeed * Time.deltaTime);
            imgHurt.color = tempColor;
            yield return null;
        }
    }
    private void OnDestroy()
    {
        EventBus.OnkillEnemy -= KillEnemy;
        EventBus.OnStatueDead -= StatueDead;
        EventBus.OnRoleHurt -= ShowImgHurt;
        EventBus.OnRoleHealhUpdate -= RoleHealthUpdate;
        EventBus.OnTimeUpdate -= TimeUpdate;
        EventBus.OnTimeRunsOut -= TimeRunsOut;
    }

    public override void ShowMe()
    {
        base.ShowMe();
        // 隐藏鼠标指针
        Cursor.visible = false;
        // 鼠标锁定在屏幕正中心
        Cursor.lockState = CursorLockMode.Locked;
    }
}
