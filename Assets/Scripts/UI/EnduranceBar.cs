using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnduranceBar : MonoBehaviour
{
    public Image imgEndurance;
    private event Action<float> OnChangeEndurance;

    private void Start()
    {
        DataMgr.Instance.RegisterScript(this);
        OnChangeEndurance += (value) =>
        {
            imgEndurance.fillAmount = value;       
        };
    }
    
    public void TriggerOnChangeEndurance(float value)
    {
        OnChangeEndurance?.Invoke(value);
    }
}
