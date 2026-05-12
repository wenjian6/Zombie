using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillUI : MonoBehaviour
{
    private CanvasGroup _canvasGroupImgKill;
    private void Awake()
    {
        _canvasGroupImgKill = GetComponent<CanvasGroup>();
        _canvasGroupImgKill.alpha = 0;
    }

    public void OnKillUIHide()
    {
        _canvasGroupImgKill.alpha = 0;
    }
}
