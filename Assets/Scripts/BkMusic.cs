using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BkMusic : MonoBehaviour
{
    private AudioSource _audioSource;
    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (!DataMgr.Instance.musicData.isMusicOn)
        {
            _audioSource.mute = true;
            _audioSource.Play();
            return;
        }
        
        _audioSource.mute = false;
        _audioSource.volume = DataMgr.Instance.musicData.musicVolume;
        _audioSource.Play();
    }
}
