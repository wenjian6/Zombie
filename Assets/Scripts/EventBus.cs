using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 事件中心
public static class EventBus
{
    // 杀敌事件
    public static event Action OnkillEnemy;
    // 角色死亡事件
    public static event Action OnRoleDead;
    // 角色受伤事件
    public static event Action<int> OnRoleDamage;
    // 角色回血事件
    public static event Action<int> OnRoleHeal;
    // 雕像死亡事件
    public static event Action OnStatueDead;
    // 播放角色受伤特效事件
    public static event Action OnRoleHurt;
    // 角色血条更新事件
    public static event Action<int,int> OnRoleHealhUpdate;
    // 时间更新事件
    public static event Action<int> OnTimeUpdate;
    // 时间结束事件
    public static event Action OnTimeRunsOut;
    
    public static void TriggerOnKillEnemy()
    {
        OnkillEnemy?.Invoke();
    }

    public static void TriggerOnRoleDead()
    {
        OnRoleDead?.Invoke();
    }

    public static void TriggerOnRoleDamage(int attack)
    {
        OnRoleDamage?.Invoke(attack);
    }

    public static void TriggerOnStatueDead()
    {
        OnStatueDead?.Invoke();
    }
    
    public static void TriggerOnRoleHurt()
    {
        OnRoleHurt?.Invoke();
    }

    public static void TriggerOnRoleHealhUpdate(int maxHealth,int currentHealth)
    {
        OnRoleHealhUpdate?.Invoke(maxHealth,currentHealth);
    }
    
    public static void TriggerOnTimeUpdate(int time)
    {
        OnTimeUpdate?.Invoke(time);
    }

    public static void TriggerOnTimeRunsOut()
    {
        OnTimeRunsOut?.Invoke();
    }
    
    public static void TriggerOnRoleHeal(int heal)
    {
        OnRoleHeal?.Invoke(heal);
    }
}
