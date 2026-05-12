

using System;
using UnityEngine;

public class RoleHurt : MonoBehaviour,IDamageable
{
    private RoleParry _parry;
    private void Awake()
    {
        _parry = GetComponent<RoleParry>();
    }

    public void TakeDamage(DamageInfo damageInfo)
    {
        if (_parry.isParry)
        {
            var monster = damageInfo.attacker.GetComponent<Monster>();
            // 播放招架音效
            SoundMgr.PlaySound(DataMgr.Instance.parryAudioClip);
            // 回复血量
            EventBus.TriggerOnRoleHeal(DataMgr.Instance.nowRoleInfo.parryDamage * 2);
            // 让怪物掉血
            monster.TriggerOnMonsterDamage(DataMgr.Instance.nowRoleInfo.parryDamage);
        }
        else
        {
            EventBus.TriggerOnRoleDamage(damageInfo.damage);
            EventBus.TriggerOnRoleHurt();// 播放受伤特效
        }
    }
}
