using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RoleLife : MonoBehaviour
{
    private bool _isDead;
    private void Start()
    {
        // 角色受伤事件
        EventBus.OnRoleDamage += RoleDamage;
        // 角色死亡事件
        EventBus.OnRoleDead += RoleDead;
        // 角色回血事件
        EventBus.OnRoleHeal += RoleHeal; 
    }
    
    private void RoleHeal(int heal)
    {
        int currentHealth = DataMgr.Instance.nowRoleInfo.health;
        int maxHealth = DataMgr.Instance.nowRoleInfo.maxHealth;
        DataMgr.Instance.nowRoleInfo.health = Mathf.Min(currentHealth + heal, maxHealth);
        EventBus.TriggerOnRoleHealhUpdate(maxHealth,DataMgr.Instance.nowRoleInfo.health);
    }
    
    private void RoleDamage(int attack)
    {
        DataMgr.Instance.nowRoleInfo.health = Mathf.Max(DataMgr.Instance.nowRoleInfo.health - attack, 0);
        SoundMgr.PlaySound(DataMgr.Instance.roleHurtAudioClip);
        EventBus.TriggerOnRoleHealhUpdate(DataMgr.Instance.nowRoleInfo.maxHealth,DataMgr.Instance.nowRoleInfo.health);
        if (DataMgr.Instance.nowRoleInfo.health <= 0 && !_isDead)
        {
            _isDead = true;
            // 触发角色死亡事件
            EventBus.TriggerOnRoleDead();
        }
    }

    private void RoleDead()
    {
        var losePanel = UIMgr.Instance.ShowPanel<LosePanel>();
        losePanel.txtLose.text = "你已死亡";
    }
    
    private void OnDestroy()
    {
        EventBus.OnRoleDamage -= RoleDamage;
        EventBus.OnRoleDead -= RoleDead;
        EventBus.OnRoleHeal -= RoleHeal;
    }
}
