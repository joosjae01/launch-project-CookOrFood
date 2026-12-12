using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

public abstract class MonsterController : MonoBehaviour,IPoolable,IDamageable
{
    [field: Header("몬스터 타입")]
    [field: SerializeField] public MonsterType Type { get; set; }
    
    [Header("몬스터 공격 타입")]
    [SerializeField] protected AttackBase _attackType;
    
    [Header("몬스터 SO")]
    [SerializeField] private MonsterSO _monsterSO;
    
    [Header("애니메이터")]
    [SerializeField] private Animator _animator;

    [Header("피격 효과음")]
    [SerializeField] private AudioClip _hitSfx;
    
    protected PlayerController _player; 
    protected BehaviorGraphAgent _behaviorAgent;
    protected NavMeshAgent _navMeshAgent;
    protected Collider _collider;
    
    public MonsterData Data { get; private set; }
    public GameObject GameObject { get => gameObject; }
    public Transform Transform { get => transform; }
    public ObjectPool Source { get; set; }
    public Animator Animator => _animator;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public BehaviorGraphAgent BehaviorAgent => _behaviorAgent;

    private bool _isReturned;
    private Coroutine _returnRoutine;
    private ISoundService _soundService;
    
    // ---------- Event Method ----------
    
    private void Awake() => CacheComponents();
    private void OnEnable() => _isReturned = false;

    // ---------- Private Method ----------

    private void CacheComponents()
    {
        if (_attackType == null) _attackType = GetComponent<AttackBase>();
        if (Data == null) Data = new MonsterData(_monsterSO);
        if (_behaviorAgent == null) _behaviorAgent = GetComponent<BehaviorGraphAgent>();
        if (_collider == null) _collider = GetComponent<Collider>();
        _behaviorAgent.enabled = false;
    }

    private void DataOff()
    {
        Data.SetIsDeadData(true);
        _collider.enabled = false;
        _behaviorAgent.enabled = false;
        
        if(_navMeshAgent != null)
        {
            _navMeshAgent.enabled = false;
        }
    }
    
    private void DataReset()
    {
        Data.SetData(_monsterSO);
        _collider.enabled = true;
        _behaviorAgent.enabled = true;
        
        if(_navMeshAgent != null)
        {
            _navMeshAgent.enabled = true;
        }
    }
    
    // ---------- Public Method ----------
    
    public void TakeDamage(float damage)
    {
        Data.CurrentHealth.Value -= damage;
        if(_soundService == null) _soundService = ServiceLocator.Get<ISoundService>();
        
        if (Data.CurrentHealth.Value <= 0)
        {
            if (Data.IsDead) return;
            _soundService.PlaySfx(_hitSfx);
            Dead();
        }
    }
    
    public void Dead()
    {
        Data.OnKilled?.Invoke(this);

        DataOff();
        
        _animator.SetTrigger("Dead");

        IDelayService delayService = ServiceLocator.Get<IDelayService>();

        _returnRoutine = delayService.Run(3f, () =>
        {
            ReturnToPool();
        });
    }
    
    public void ReturnToPool()
    {
        if (_isReturned) return;
        DataReset();
        Source.Push(this);

        IDelayService delayService = ServiceLocator.Get<IDelayService>();
        if (_returnRoutine != null)
        {
            delayService.Stop(_returnRoutine);
            _returnRoutine = null;
        }

        _isReturned = true;
    }
}
