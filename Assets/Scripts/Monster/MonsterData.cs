using System;

public class MonsterData
{
    private string _name;
    private float _maxHealth;
    private float _damage;
    private float _speed;
    private float _attackRange;
    private float _attackCoolTime;
    private bool _isDead;

    public string Name => _name;
    public float MaxHealth => _maxHealth;
    public float Damage => _damage;
    public float Speed => _speed;
    public float AttackRange => _attackRange;
    public float AttackCoolTime => _attackCoolTime;
    public bool IsDead => _isDead;
        

    public ObservableProperty<float> CurrentHealth = new(0);
    public Action<MonsterController> OnKilled;

    public MonsterData(MonsterSO so)
    {
        SetData(so);
    }

    public void SetData(MonsterSO so)
    {
        _name = so.Name;
        _maxHealth = so.MaxHealth;
        _damage = so.Damage;
        _speed = so.Speed;
        _attackRange = so.AttackRange;
        _attackCoolTime = so.AttackCoolTime;
        CurrentHealth.Value = so.MaxHealth;
        _isDead = false;
    }

    public void SetSpeedData(float value)
    {
        _speed = value;
    }

    public void SetIsDeadData(bool value)
    {
        _isDead = value;
    }
}
