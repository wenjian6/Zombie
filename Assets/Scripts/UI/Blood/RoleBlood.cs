using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleBlood : Blood
{
    protected override void Subscribe()
    {
        OnHpChange += (maxHealth,currentHealth) =>
        {
            StartCoroutine(ChangeHealth(maxHealth,currentHealth));
        };
    }
}
