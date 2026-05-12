using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Debug1 : MonoBehaviour
{
    private Monster _monster;
    
    private void Awake()
    {
        _monster = GetComponent<Monster>();
    }

    private void Start()
    {
        _monster.monsterInfo = DataMgr.Instance.monsterInfos[0].Clone();
        _monster.damageInfo = new DamageInfo(_monster.monsterInfo.attack, _monster.gameObject);
    }
}
