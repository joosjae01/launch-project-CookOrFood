using Unity.Behavior;
using UnityEngine;

public class MonsterController : MonoBehaviour,IPoolable,IDamageable, IMonster
{
    [field: Header("몬스터 타입")]
    [field: SerializeField] public MonsterType Type { get; set; }
    
    [Header("몬스터 공격 타입")]
    [SerializeField] private AttackBase _attackType;
    
    [Header("몬스터 SO")]
    [SerializeField] private MonsterSO _monsterSO;
    
    [Header("애니메이터")]
    [SerializeField] private Animator _animator;
    
    private PlayerController _player;
    private BehaviorGraphAgent _behaviorAgent;
    
    public MonsterData Data { get; private set; }
    public GameObject GameObject { get => gameObject; }
    public Transform Transform { get => transform; }
    public ObjectPool Source { get; set; }
    public Animator Animator => _animator;
    
    // ---------- Event Method ----------
    
    private void Awake() => CacheComponents();
    
    private void Start() => Init();
    
    // ---------- Private Method ----------
    
    private void CacheComponents()
    {
        if (_attackType == null) _attackType = GetComponent<AttackBase>();
        if (Data == null) Data = new MonsterData(_monsterSO);
        if (_behaviorAgent == null) _behaviorAgent = GetComponent<BehaviorGraphAgent>();
    }

    private void Init()
    {
        _player = ServiceLocator.Get<PlayerController>();
        _behaviorAgent.SetVariableValue("player", _player.transform);
        _behaviorAgent.SetVariableValue("attackType", _attackType);
        _behaviorAgent.SetVariableValue("moveSpeed", Data.Speed);
        _behaviorAgent.SetVariableValue("attackRange", Data.AttackRange);
        _behaviorAgent.SetVariableValue("attackCoolTime", Data.AttackCoolTime);
    }
    
    // ---------- Public Method ----------
    
    public void TakeDamage(float damage)
    {
        Data.CurrentHealth.Value -= damage;

        if (Data.CurrentHealth.Value <= 0)
        {
            Dead();
        }
    }
    
    public void Dead()
    {
        Debug.Log("몬스터 사망");
        Data.OnKilled?.Invoke(this);
        Data.SetIsDeadData(true);
        _behaviorAgent.enabled = false;
        
        _animator.SetTrigger("Dead");

        IDelayService delayService = ServiceLocator.Get<IDelayService>();

        delayService.Run(3f, () =>
        {
            DataReset();
            ReturnToPool();
        });
    }
    
    public void DataReset()
    {
        Data.CurrentHealth.Value = Data.MaxHealth.Value;
        Data.SetIsDeadData(false);
        _behaviorAgent.enabled = true;
    }
    
    public void ReturnToPool()
    {
        Source.Push(this);
    }
}
