using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeginMainCamera : MonoBehaviour
{
    public void ShowChooseRolePanel()
    {
        UIMgr.Instance.ShowPanel<ChooseRolePanel>();
    }
    
    public void ShowBeginPanel()
    {
        UIMgr.Instance.ShowPanel<BeginPanel>();
    }
}
