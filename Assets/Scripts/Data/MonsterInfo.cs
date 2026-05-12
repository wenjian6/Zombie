using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterInfo 
{
    public int id;
    public string name;
    public int health;
    public int maxHealth;
    public int attack;
    
    public MonsterInfo Clone()
    {
        var monsterInfo = new MonsterInfo();
        monsterInfo.id = id;
        monsterInfo.name = name;
        monsterInfo.health = health;
        monsterInfo.maxHealth = maxHealth;
        monsterInfo.attack = attack;
        return monsterInfo;
    }
}
