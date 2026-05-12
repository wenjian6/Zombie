using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EvilStatue : MonoBehaviour
{
    public StatueInfo statueInfo;
    private StatueBlood _statueBlood;
    private Transform _roleTransform;
    [SerializeField] private float checkDistance = 15f; // 雕像与角色的距离小于这个值会显示雕像血量
    private event Action<int> OnStatueDamage;
    public bool isDead = false;
    
    private void Awake()
    {
        statueInfo = DataMgr.Instance.statueInfo.Clone();
        var objs = GameObject.FindGameObjectsWithTag("StatueBlood");
        foreach (var obj in objs)
        {
            switch (gameObject.name)
            {
                case "EvilStatue1":
                    if (obj.name == "Statue1Blood")
                    {
                        _statueBlood = obj.GetComponent<StatueBlood>();
                        _statueBlood.TriggerOnStatueBloodHide();
                    }
                    break;
                case "EvilStatue2":
                    if (obj.name == "Statue2Blood")
                    {
                        _statueBlood = obj.GetComponent<StatueBlood>();
                        _statueBlood.TriggerOnStatueBloodHide();
                    }
                    break;
                case "EvilStatue3":
                    if (obj.name == "Statue3Blood")
                    {
                        _statueBlood = obj.GetComponent<StatueBlood>();
                        _statueBlood.TriggerOnStatueBloodHide();
                    }
                    break;
                case "EvilStatue4":
                    if (obj.name == "Statue4Blood")
                    {
                        _statueBlood = obj.GetComponent<StatueBlood>();
                        _statueBlood.TriggerOnStatueBloodHide();
                    }
                    break;
            }
        }
    }

    private void Start()
    {
        _roleTransform = GameObject.FindWithTag("Role").transform;
        OnStatueDamage += damage =>
        {
            statueInfo.health = Mathf.Max(statueInfo.health - damage,0);
            // 更新血条
            _statueBlood.TriggerOnHpChange(statueInfo.maxHealth,statueInfo.health);
            if (statueInfo.health <= 0)
            {
                // 触发雕像死亡事件
                isDead = true;
                Destroy(_statueBlood.gameObject);
                Destroy(transform.root.gameObject);
                EventBus.TriggerOnStatueDead();
            }
        };
    }

    private void Update()
    {
        if (Vector3.Distance(transform.position,_roleTransform.position) < checkDistance)
        {
            _statueBlood.TriggerOnStatueBloodShow();
        }
        else
        {
            if (_statueBlood.gameObject.activeSelf)
            {
                _statueBlood.TriggerOnStatueBloodHide();   
            }
        }
    }

    public void TriggerOnStatueDamage(int damage)
    {
        OnStatueDamage?.Invoke(damage);
    }
}
