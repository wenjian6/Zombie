

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public abstract class Blood : MonoBehaviour
{
    // 缓冲条
    public Image imgBuffer;
    // 当前血量条
    public Image imgHealth;
    // 事件
    protected event Action<int,int> OnHpChange;
    private float _bufferSpeed = 1.5f; // 缓冲条变化速度
    
    public void TriggerOnHpChange(int maxHealth, int currentHealth)
    {
        OnHpChange?.Invoke(maxHealth, currentHealth);
    }
    
    protected abstract void Subscribe();
    
    protected IEnumerator ChangeHealth(int maxHealth,int currentHealth)
    {
        var targetFillAmount = (float)currentHealth / maxHealth;
        // 更新血量
        imgHealth.fillAmount = targetFillAmount;
        yield return new WaitForSeconds(0.2f);
        // 更新缓冲条
        while (!Mathf.Approximately(imgBuffer.fillAmount,targetFillAmount))
        {
            imgBuffer.fillAmount = Mathf.MoveTowards(imgBuffer.fillAmount,targetFillAmount,Time.deltaTime * _bufferSpeed);
            yield return null;
        }
    }
    
    private void Start()
    {
        Subscribe();
    }
}
