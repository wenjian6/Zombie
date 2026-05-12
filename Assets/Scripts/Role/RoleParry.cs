

using System;
using UnityEngine;

public class RoleParry : MonoBehaviour
{
    public bool isParry; // 当前是否处于招架状态
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            _animator.SetTrigger("Parry");
        }
    }
    
    // 招架动画事件
    private void EnableParry()
    {
        isParry = true;
    }

    private void DisableParry()
    {
        isParry = false;
    }
}