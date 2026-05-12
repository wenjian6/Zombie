

using System;
using UnityEngine;

public class StatueBlood : Blood
{
    private event Action OnStatueBloodShow;
    private event Action OnStatueBloodHide;
    protected override void Subscribe()
    {
        OnHpChange += (maxHealth,currentHealth) =>
        {
            StartCoroutine(ChangeHealth(maxHealth,currentHealth));
        };

        OnStatueBloodShow += () =>
        {
            gameObject.SetActive(true);
        };

        OnStatueBloodHide += () =>
        {
            gameObject.SetActive(false);
        };
    }
    
    public void TriggerOnStatueBloodShow()
    {
        OnStatueBloodShow?.Invoke();
    }

    public void TriggerOnStatueBloodHide()
    {
        OnStatueBloodHide?.Invoke();
    }
}
