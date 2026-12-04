using UnityEngine;
using System;
using Unity.Behavior;
using Action = System.Action;

public class MonsterData
{
    private string _name;
    private float _damage;
    private float _speed;
    private float _attackRange;
    private float _attackCoolTime;
    private bool _isDead;

    public string Name => _name;
    public float Damage => _damage;
    public float Speed => _speed;
    public float AttackRange => _attackRange;
    public float AttackCoolTime => _attackCoolTime;
    public bool IsDead => _isDead;

    public ObservableProperty<float> CurrentHealth = new(0);
    public ObservableProperty<float> MaxHealth= new(0);
    public Action<MonsterController> OnKilled;

    public MonsterData(MonsterSO so)
    {
        SetData(so);
    }

    public void SetData(MonsterSO so)
    {
        _name = so.name;
        _damage = so.damage;
        _speed = so.speed;
        _attackRange = so.attackRange;
        _attackCoolTime = so.attackCoolTime;
        MaxHealth.Value = so.maxHealth;
        CurrentHealth.Value = so.maxHealth;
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
