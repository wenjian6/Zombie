using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChooseRolePanel : BasePanel
{
    public Button btnLeft;
    public Button btnRight;
    public Button btnBack;
    public Button btnSure;
    private Transform _rolePos;
    private int _nowChooseId = 1;

    public override void Awake()
    {
        base.Awake();
        _rolePos = GameObject.Find("RolePos").transform;
    }

    public override void Subscribe()
    {
        btnRight.onClick.AddListener(() =>
        {
            _nowChooseId++;
            if (_nowChooseId > DataMgr.Instance.roleInfos.Count)
            {
                _nowChooseId--;
                return;
            }
            ShowRole(_nowChooseId);
        });

        btnLeft.onClick.AddListener(() =>
        {
            _nowChooseId--;
            if (_nowChooseId < 1)
            {
                _nowChooseId++;
                return;
            }
            ShowRole(_nowChooseId);
        });
        
        btnBack.onClick.AddListener(() =>
        {
            var animator = GameObject.Find("BeginMainCamera").GetComponent<Animator>();
            UIMgr.Instance.HidePanel("ChooseRolePanel");
            animator.SetBool("IsChooseRole", false);
        });
        
        btnSure.onClick.AddListener(() =>
        {
            DataMgr.Instance.nowRoleInfo = DataMgr.Instance.roleInfos[_nowChooseId - 1].Clone();
            UIMgr.Instance.ShowPanel<InputNamePanel>();
        });
    }

    public override void ShowMe()
    {
        base.ShowMe();
        ShowRole(_nowChooseId);        
    }

    private void ShowRole(int id)
    {
        var oldRole = GameObject.FindWithTag("Role");
        if (oldRole is not null)
        {
            Destroy(oldRole.gameObject);
        }
        DataMgr.Instance.nowRoleInfo = DataMgr.Instance.roleInfos[_nowChooseId - 1].Clone();
        var obj = Resources.Load<GameObject>("Role/Role" + id);
        var newRole = Instantiate(obj,_rolePos.position, _rolePos.rotation);
        newRole.GetComponent<CharacterController>().enabled = false;
        newRole.GetComponent<RoleMove>().enabled = false;
        newRole.GetComponent<RoleAttack>().enabled = false;
        newRole.GetComponent<RoleLife>().enabled = false;
    }
}
