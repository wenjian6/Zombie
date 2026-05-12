using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleAttack : MonoBehaviour
{
    private AudioClip _weaponSound;
    private Animator _animator;
    private IWeapon _weapon;
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _weapon = GetComponentInChildren<IWeapon>();
        _weaponSound = Resources.Load<AudioClip>(DataMgr.Instance.nowRoleInfo.weaponSound);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _animator.SetTrigger("Attack");
        }
    }

    // 攻击动画事件触发
    private void OnAttack()
    {
        _weapon.Attack();
        SoundMgr.PlaySound(_weaponSound);
    }
}
