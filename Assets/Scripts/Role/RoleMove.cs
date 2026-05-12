using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleMove : MonoBehaviour   
{
    // 组件引用
    private Animator _animator;
    private CharacterController _cc;
    // 跳跃和重力
    [SerializeField] private float gravity = -100f; // 重力加速度
    public float jumpHeight = 2f; // 跳跃的固定高度
    // 移动设置
    [SerializeField] private float rotateSpeed = 2f; // 旋转速度
    [SerializeField] private float runSpeed = 3f; // 跑步速度
    [SerializeField] private float walkSpeed = 1.5f; // 走路速度
    // 最大耐力值
    [SerializeField] private float staminaLimit = 2.5f;
    // 运行时变量
    private float _hAxis,_vAxis; // 水平和竖直轴向输入
    private float _verticalVelocity; // 用于模拟受重力产生的竖直速度
    private float _currentAnimBlend = 0.5f; // 当前动画混合值
    private bool _isRunning; // 当前是否处于跑步状态
    private float _stamina; // 当前耐力值
    private float _moveSpeed; // 移速
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _cc = GetComponent<CharacterController>();
    }

    private void Start()
    {
        _stamina = staminaLimit;
        _moveSpeed = walkSpeed;
        EventBus.OnStatueDead += StatueDead;
    }

    private void Update()
    {
        HandleInput();
        HandleRotation();
        HandleMove();
        HandleAnimation();
    }

    // 输入
    private void HandleInput()
    {
        // wasd移动
        _hAxis = Input.GetAxis("Horizontal");
        _vAxis = Input.GetAxis("Vertical");
        // 跑
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (_stamina > 0f)
            {
                _isRunning = true;
                _moveSpeed = runSpeed;
                _stamina -= Time.deltaTime;
            }
            else
            {
                _isRunning = false;
                _moveSpeed = walkSpeed;
                _stamina = 0f;
            }
        }
        // 取消跑
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            _isRunning = false;
            _moveSpeed = walkSpeed;
        }
        // 不跑步时回复耐力
        if (!_isRunning && !Input.GetKey(KeyCode.LeftShift))
        {
            _stamina += Time.deltaTime;
            if (_stamina > staminaLimit)
            {
                _stamina = staminaLimit;
            }
        }

        var enduranceBar = DataMgr.Instance.script as EnduranceBar;
        enduranceBar?.TriggerOnChangeEndurance(_stamina / staminaLimit);
        
        // 跳跃
        if (Input.GetKeyDown(KeyCode.Space) && _cc.isGrounded)
        {
            _verticalVelocity = Mathf.Sqrt(-2 * gravity * jumpHeight);
        }
    }
    // 旋转
    private void HandleRotation()
    {
        // 旋转
        transform.Rotate(Vector3.up, Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime);
    }
    // 自定义模拟重力的移动
    private void HandleMove()
    {
        // 如果当前接触地面，则给一个恒定向下的压力
        if (_cc.isGrounded && _verticalVelocity < 0f )
        {
            _verticalVelocity = -2f;
        }
        // 如果未接触地面，则模拟受重力下落
        else
        {
            _verticalVelocity += gravity * Time.deltaTime;
        }
        // 计算合速度
        var xzVelocity = (transform.forward * _vAxis + transform.right * _hAxis).normalized * _moveSpeed; // 水平面速度
        Vector3 finalVelocity = xzVelocity; 
        finalVelocity.y = _verticalVelocity; // 给与竖直速度分量，形成最终速度
        // 调用移动API
        _cc.Move(finalVelocity * Time.deltaTime);
    }
    // 动画
    private void HandleAnimation()
    {
        float targetAnimBlend = _isRunning ? 1f : 0.5f; // 目标混合值
        _currentAnimBlend = Mathf.Lerp(_currentAnimBlend, targetAnimBlend, Time.deltaTime);
        // 播放移动动画
        _animator.SetFloat("HSpeed",_hAxis * _currentAnimBlend);
        _animator.SetFloat("VSpeed",_vAxis * _currentAnimBlend);
    }

    private void StatueDead()
    {
        walkSpeed *= 1.5f;
        runSpeed *= 1.2f;
    }

    private void OnDestroy()
    {
        EventBus.OnStatueDead -= StatueDead;
    }
}
