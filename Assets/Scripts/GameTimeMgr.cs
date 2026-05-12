using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameTimeMgr : MonoBehaviour
{
    private float _maxGameTime = 200f;// 游戏总共时间
    private float _currentTime;// 当前时间
    private int _currentSecond;
    private int _lastSecond; // 记录上一个整数秒
    private bool _isTimeRunsOut = false;

    private void Start()
    {
        _currentTime = _maxGameTime;
        _lastSecond = Mathf.CeilToInt(_currentTime);
        _currentSecond = _lastSecond;
        EventBus.TriggerOnTimeUpdate(_currentSecond);
    }

    private void Update()
    {
        if (_isTimeRunsOut)
        {
            return;
        }
        
        _currentTime -= Time.deltaTime;
        _currentSecond = Mathf.CeilToInt(_currentTime);// 记录当前整数秒
        // 如果当前整数秒与上一个整数秒不相等
        if (_currentSecond != _lastSecond)
        {
            // 触发UI更新事件
            EventBus.TriggerOnTimeUpdate(_currentSecond);
        }

        if (_currentTime <= 0)
        {
            _currentTime = 0f;
            _isTimeRunsOut = true;
        }

        if (_isTimeRunsOut)
        {
            // 触发时间结束事件
            EventBus.TriggerOnTimeRunsOut();
        }
    }
}
