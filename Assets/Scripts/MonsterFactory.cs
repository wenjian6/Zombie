using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class MonsterFactory 
{
    /// <summary>
    /// 根据随机数在指定位置，按照指定角度创建指定数量的僵尸
    /// </summary>
    /// <param name="num">僵尸数量</param>
    /// <param name="targetTrans">指定位置和角度</param>
    public static void CreateMonster(int num,Transform targetTrans)
    {
        for (int i = 0; i < num; i++)
        {
            // 生成随机数，根据随机数加载资源
            var random = Random.Range(1,DataMgr.Instance.monsterInfos.Count + 1);
            var randomMonsterInfo = DataMgr.Instance.monsterInfos[random - 1].Clone(); 
            var obj1 = Resources.Load<GameObject>("Monster/" + randomMonsterInfo.name);
            // 确定方向和位置，进行实例化
            var v2 = Random.insideUnitCircle;
            var randomDir = new Vector3(v2.x,0f,v2.y).normalized;
            var randomMagnitude = Random.Range(0,4);
            var obj2 = GameObject.Instantiate(obj1,targetTrans.position + randomDir * randomMagnitude,targetTrans.rotation);
            // 初始化僵尸的数据
            var monster = obj2.GetComponent<Monster>();
            monster.monsterInfo = randomMonsterInfo;
            monster.damageInfo = new DamageInfo(monster.monsterInfo.attack, obj2);
        }
    }
}
