using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class Monster : MonoBehaviour
{
    // 怪物数据
    public MonsterInfo monsterInfo;
    public DamageInfo damageInfo;
    // 组件获取
    private Animator _animator;
    private NavMeshAgent _agent;
    private Transform _target;
    private MonsterBlood _blood;
    // 常量
    [SerializeField] private float attackCd = 2.5f; // 攻击间隔时间
    [SerializeField] private float rotateSpeed = 10f;
    // 运行时变量
    private float _attackTime; // 上一次的攻击时间
    private bool _isAttack = true;
    private bool _isBornReady = false;
    public bool isDead = false;
    // 事件
    private event Action OnMonsterDead; // 怪物死亡
    private event Action<int> OnMonsterDamage; // 怪物受伤
    
    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
        _blood = GetComponentInChildren<MonsterBlood>();
    }

    private void Start()
    {
        _target = GameObject.FindGameObjectWithTag("Role").transform;
        // 怪物死亡
        OnMonsterDead += () =>
        {
            isDead = true;
            // 播放死亡动画
            _animator.SetBool("Dead", true);
            // 播放死亡音效
            SoundMgr.PlaySound(Resources.Load<AudioClip>("Music/Dead"));
            // 延迟删除
            Destroy(gameObject, 3f);
        };
        // 怪物受伤
        OnMonsterDamage += (attack) =>
        {
            monsterInfo.health = Mathf.Max(monsterInfo.health - attack, 0);
            // 触发更新血条事件
            _blood.TriggerOnHpChange(monsterInfo.maxHealth,monsterInfo.health);
            if (monsterInfo.health <= 0)
            {
                monsterInfo.health = 0;
                TriggerOnMonsterDead();// 触发怪物死亡事件
                EventBus.TriggerOnKillEnemy(); // 触发杀敌事件     
            }
            // 播放受击动画
            _animator.SetTrigger("Wound");
        };
    }

    private void Update()
    {
        if (Vector3.Distance(transform.position,_target.position) > _agent.stoppingDistance)
        {
            if (_isBornReady && !isDead)
            {
                _agent.isStopped = false;
                _agent.SetDestination(_target.position);
                _animator.SetBool("Move", true);   
            }
        }
        else
        {
            FaceTarget();
            _agent.isStopped = true;
            _animator.SetBool("Move", false);
            if (_isAttack && !_animator.GetCurrentAnimatorStateInfo(0).IsName("Born")
                && !_animator.GetCurrentAnimatorStateInfo(1).IsName("Wound") 
                && !isDead)
            {
                _attackTime = Time.time;
                _animator.SetTrigger("Attack");
                _isAttack = false;
            }
            if (Time.time > _attackTime + attackCd)
            {
                _isAttack = true;
            }
        }
    }
    
    private void FaceTarget()
    {
        var targetRotation = Quaternion.LookRotation(_target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotateSpeed);
    }

    // 攻击动画触发的函数
    public void OnAttack()
    {
        var colliders = Physics.OverlapSphere(transform.position + transform.forward + transform.up,1f,1 << LayerMask.NameToLayer("Role"));
        if (colliders.Length == 0)
        {
            return;
        }
        foreach (var collider in colliders)
        {
            if (collider.gameObject.layer == LayerMask.NameToLayer("Role"))
            {
                var roleHurt = collider.GetComponent<RoleHurt>();
                roleHurt.TakeDamage(damageInfo);
                break;
            }
        }
    }
    
    // 出生动画事件触发
    public void OnBornReady()
    {
        _isBornReady = true;
    }

    public void TriggerOnMonsterDead()
    {
        OnMonsterDead?.Invoke();
    }

    public void TriggerOnMonsterDamage(int damage)
    {
        OnMonsterDamage?.Invoke(damage);
    }
}
