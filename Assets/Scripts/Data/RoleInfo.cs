using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleInfo 
{
    public int id;
    public string name;
    public int health;
    public int maxHealth;
    public int attack;
    public int parryDamage;
    public string weaponSound;
    
    public RoleInfo Clone()
    {
        var roleInfo = new RoleInfo();
        roleInfo.id = id;
        roleInfo.name = name;
        roleInfo.health = health;
        roleInfo.maxHealth = maxHealth;
        roleInfo.attack = attack;
        roleInfo.weaponSound = weaponSound;
        roleInfo.parryDamage = parryDamage;
        return roleInfo;
    }
}
