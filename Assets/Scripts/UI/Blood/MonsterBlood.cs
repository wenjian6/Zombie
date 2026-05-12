using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.ImageEffects;

public class MonsterBlood : Blood
{
    private Transform _role;
    private void Update()
    {
        var temp = _role.position - transform.position;
        temp.y = 0;
        transform.rotation = Quaternion.LookRotation(temp);
    }
    
    protected override void Subscribe()
    {
        _role = GameObject.FindGameObjectWithTag("Role").transform;
        OnHpChange += (maxHealth,currentHealth) =>
        {
            StartCoroutine(ChangeHealth(maxHealth,currentHealth));
        };
    }
}
