using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knife : MonoBehaviour,IWeapon
{
    [SerializeField] private Transform roleTransform;
    
    public void Attack()
    {
        // 范围检测
        var pos = roleTransform.position + roleTransform.forward + roleTransform.up;
        var colliders = Physics.OverlapSphere(pos, 0.1f, 1 << LayerMask.NameToLayer("Monster") | 1 << LayerMask.NameToLayer("Statue"));
        if (colliders.Length == 0)
        {
            return;
        }
        foreach (var collider in colliders)
        {
            if (collider.gameObject.layer == LayerMask.NameToLayer("Monster"))
            {
                var monster = collider.GetComponent<Monster>();
                if (!monster.isDead)
                {
                    monster.TriggerOnMonsterDamage(DataMgr.Instance.nowRoleInfo.attack);
                }                                                                                                                        
            }
            else if (collider.gameObject.layer == LayerMask.NameToLayer("Statue"))
            {
                var evilStatue = collider.GetComponent<EvilStatue>();
                if (!evilStatue.isDead)
                {
                    evilStatue.TriggerOnStatueDamage(DataMgr.Instance.nowRoleInfo.attack);   
                }
            } 
        }
    }
}
