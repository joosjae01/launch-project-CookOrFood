using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class MonsterController : MonoBehaviour,IPoolable,IDamageable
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
    
    // ---------- Event Method ----------
    
    private void Awake() => CacheComponents();
    
    private void Start() => Init();
    
    // ----------------------------------
    
    private void CacheComponents()
    {
        if (_attackType == null) _attackType = GetComponent<AttackBase>();
        if (Data == null) Data = new MonsterData(_monsterSO);
        if (_behaviorAgent == null) _behaviorAgent = GetComponent<BehaviorGraphAgent>();
        
    }

    private void Init()
    {
        _player = GameManager.Instance.CurrentPlayer;
        _behaviorAgent.SetVariableValue("player", _player.transform);
        _behaviorAgent.SetVariableValue("attackType", _attackType);
        _behaviorAgent.SetVariableValue("moveSpeed", Data.Speed);
        _behaviorAgent.SetVariableValue("attackRange", Data.AttackRange);
        _behaviorAgent.SetVariableValue("attackCoolTime", Data.AttackCoolTime);
        
    }
    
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
        Data.OnKilled.Invoke(this);
        Data.SetIsDeadData(true);
        
        _animator.SetTrigger("Dead");
        
        DataReset();
        ReturnToPool();
    }
    
    public void DataReset()
    {
        Data.CurrentHealth.Value = Data.MaxHealth.Value;
        Data.SetIsDeadData(false);
    }
    
    public void ReturnToPool()
    {
        Source.Push(this);
    }
}
