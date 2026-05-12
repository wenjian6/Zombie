using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class BasePanel : MonoBehaviour
{
    protected CanvasGroup _canvasGroup;
    // 是否淡入显示面板
    private bool _isFading;
    // 用于销毁面板的回调函数
    private UnityAction _callback;
    // 是否开启淡入淡出功能
    public bool isOpenFade = true;
    
    // 面板显示
    public virtual void ShowMe()
    {
        // 淡入
        if (isOpenFade)
        {
            _isFading = true;   
        }
    }
    // 面板销毁
    public virtual void HideMe(UnityAction callback)
    {
        // 淡出
        if (isOpenFade)
        {
            _isFading = false;   
        }
        _callback = callback;
    }
    // 订阅组件
    public abstract void Subscribe();

    public virtual void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 0;
    }

    public virtual void Start()
    {
        Subscribe();
    }

    public virtual void Update()
    {
        if (isOpenFade)
        {
            // 淡入面板
            if (_isFading && _canvasGroup.alpha != 1f)
            {
                _canvasGroup.alpha += Time.deltaTime;
                if (_canvasGroup.alpha >= 1f)
                {
                    _canvasGroup.alpha = 1f; 
                }   
            }
            // 淡出面板
            else if (!_isFading)
            {
                _canvasGroup.alpha -= Time.deltaTime;
                if (_canvasGroup.alpha <= 0f)
                {
                    // 销毁
                    _callback?.Invoke();
                }
            }   
        }
    }
}
