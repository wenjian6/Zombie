using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 动画事件转发器
/// 解决Unity的动画事件只能在Animator所在的物体上找事件函数的缺陷
/// </summary>
public class AnimEventForward : MonoBehaviour
{
    [SerializeField] private UnityEvent onAttack;
    
    public void EnableAttackCollider()
    {
        
    }
}
