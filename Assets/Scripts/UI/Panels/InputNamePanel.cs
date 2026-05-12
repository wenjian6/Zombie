using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InputNamePanel :BasePanel
{
    public InputField inputName;
    public Button btnContinue;
    public override void Subscribe()
    {
        inputName.text = DataMgr.Instance.playerInfo.name;
        btnContinue.onClick.AddListener(() =>
        {
            if (inputName.text == "")
            {
                var tipPanel = UIMgr.Instance.ShowPanel<TipPanel>();
                tipPanel.txtTip.text = "名字不能为空";
            }
            else
            {
                DataMgr.Instance.playerInfo.name = inputName.text;
                DataMgr.Instance.SavePlayerInfo();
            
                UIMgr.Instance.HideAllPanels();
                UIMgr.Instance.ShowPanel<GamePanel>();
                SceneManager.LoadScene("GameScene");   
            }
        });
    }
}
