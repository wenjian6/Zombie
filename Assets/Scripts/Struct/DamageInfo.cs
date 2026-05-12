

using UnityEngine;

public struct DamageInfo
{
    public int damage;
    public GameObject attacker;

    public DamageInfo(int damage, GameObject attacker)
    {
        this.damage = damage;
        this.attacker = attacker;
    }
}
