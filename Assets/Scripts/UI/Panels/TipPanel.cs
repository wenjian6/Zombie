using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

public class TipPanel : BasePanel
{
    public Text txtTip;
    public Button btnSure;
    public override void Subscribe()
    {
        btnSure.onClick.AddListener(() =>
        {
            UIMgr.Instance.HidePanel("TipPanel");
        });
    }
    
}
