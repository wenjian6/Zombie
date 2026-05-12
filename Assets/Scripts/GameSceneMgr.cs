using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameSceneMgr : MonoBehaviour
{
    private static GameSceneMgr _instance;
    public static GameSceneMgr Instance => _instance;
    private Coroutine _coroutine;
    private Transform[] _monsterBornTrans;// 怪物出生位置和旋转
    
    private void Awake()
    {
        _instance = this;
        // 根据DataMgr中记录的角色信息，创建相应角色
        var roleName = DataMgr.Instance.nowRoleInfo.name;
        var obj = Resources.Load<GameObject>("Role/" + roleName);
        // 确定位置和角度
        var roleTransform = GameObject.Find("RolePos").transform;
        Instantiate(obj, roleTransform.position, roleTransform.rotation);
        // 获取僵尸出生点信息
        GetEvilSourceTransforms();
    }

    private void Start()
    {
        EventBus.OnStatueDead += StatueDead;
        _coroutine = StartCoroutine(CreateZombieWithTime(25f, 1));
    }

    private void StatueDead()
    {
        StopCoroutine(_coroutine);
        _coroutine = StartCoroutine(WaitAndRestartCoroutine());
    }
    
    private IEnumerator WaitAndRestartCoroutine()
    {
        yield return null;
        GetEvilSourceTransforms();
        _coroutine = StartCoroutine(CreateZombieWithTime(15f, 1));
    }
        
    /// <summary>
    /// 每隔一段时间就创建指定数量的僵尸
    /// </summary>
    /// <param name="time">间隔时间</param>
    /// <param name="num">僵尸数量</param>
    /// <returns></returns>
    private IEnumerator CreateZombieWithTime(float time,int num)
    {
        while (true)
        {
            for (int i = 0; i < _monsterBornTrans.Length; i++)
            {
                if (_monsterBornTrans[i] is not null)
                {
                    MonsterFactory.CreateMonster(num,_monsterBornTrans[i]);   
                }
                yield return null;  
            }
            yield return new WaitForSeconds(time);   
        }
    }
    
    // 遍历并获取场上的恶魔之源
    private void GetEvilSourceTransforms()
    {
        var gameObjects = GameObject.FindGameObjectsWithTag("EvilSource");
        _monsterBornTrans = new Transform[gameObjects.Length];
        for (int i = 0; i < gameObjects.Length; i++)
        {
            _monsterBornTrans[i] = gameObjects[i].transform;
        }
    }

    private void OnDestroy()
    {
        EventBus.OnStatueDead -= StatueDead;
    }
}
