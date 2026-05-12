using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    public Button btnExit;
    public Toggle togMusic;
    public Slider sliMusic;
    public Toggle togSound;
    public Slider sliSound;
    private AudioSource _audioSource;
    
    public override void Subscribe()
    {
        togMusic.onValueChanged.AddListener(value =>
        {
            if (value)
            {
                // 开启音乐
                _audioSource.mute = false;
                // 更新数据
                DataMgr.Instance.musicData.isMusicOn = true;
            }
            else
            {
                // 关闭音乐
                _audioSource.mute = true;
                // 更新数据
                DataMgr.Instance.musicData.isMusicOn = false;
            }
        });
        
        sliMusic.onValueChanged.AddListener(value =>
        {
            _audioSource.volume = value;
            DataMgr.Instance.musicData.musicVolume = value;
        });
        
        togSound.onValueChanged.AddListener(value =>
        {
            if (value)
            {
                // 更新数据
                DataMgr.Instance.musicData.isSoundOn = true;
            }
            else
            {
                // 更新数据
                DataMgr.Instance.musicData.isSoundOn = false;
            }
        });
        
        sliSound.onValueChanged.AddListener(value =>
        {
            DataMgr.Instance.musicData.soundVolume = value;
        });
        
        btnExit.onClick.AddListener(() =>
        {
            // 保存数据到硬盘
            DataMgr.Instance.SaveMusicData();
            // 隐藏面板
            UIMgr.Instance.HidePanel("SettingPanel");
        });
    }

    public override void ShowMe()
    {
        base.ShowMe();
        _canvasGroup.alpha = 1f;
        // 根据读取的音乐类数据，更新UI控件的表现
        togMusic.isOn = DataMgr.Instance.musicData.isMusicOn;
        sliMusic.value = DataMgr.Instance.musicData.musicVolume;
        togSound.isOn = DataMgr.Instance.musicData.isSoundOn;
        sliSound.value = DataMgr.Instance.musicData.soundVolume;
    }

    public override void HideMe(UnityAction callback)
    {
        base.HideMe(callback);
        _canvasGroup.alpha = 0;
        callback?.Invoke();
    }

    public override void Start()
    {
        _audioSource = GameObject.FindWithTag("MainCamera").GetComponent<AudioSource>();
        base.Start();
    }
}
