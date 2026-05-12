using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    private Transform _targetRole;
    public float moveSpeed;
    public float rotateSpeed;
    private Vector3 _targetPos;
    private Quaternion _targetRot;
    private float _xAxisAngle = 25f;
    [SerializeField] private float forwardOffSet = -10f;
    [SerializeField] private float upOffSet = 8f; 
    

    private void Start()
    {
        // 找到角色物体
        _targetRole = GameObject.FindWithTag("Role").transform;
        // 初始化相机位置
        transform.position = _targetRole.position + _targetRole.forward * forwardOffSet + _targetRole.up * (upOffSet + 4f);
        transform.rotation = _targetRole.rotation;
    }

    private void LateUpdate()
    {
        // 计算位置
        _targetPos = _targetRole.position + _targetRole.forward * forwardOffSet + _targetRole.up * upOffSet;
        transform.position = Vector3.Lerp(transform.position, _targetPos, Time.deltaTime * moveSpeed);
        
        // 计算旋转
        _xAxisAngle -= Input.GetAxis("Mouse Y");
        _xAxisAngle = Mathf.Clamp(_xAxisAngle, -30f, 30f);
        _targetRot = _targetRole.rotation * Quaternion.AngleAxis(_xAxisAngle, Vector3.right);
        transform.rotation = Quaternion.Lerp(transform.rotation, _targetRot, Time.deltaTime * rotateSpeed);
    }
}
