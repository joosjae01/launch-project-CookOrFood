using System;
using UnityEngine;

public abstract class AttackBase : MonoBehaviour
{
    [SerializeField] protected PlayerController _targetPlayer;
    [SerializeField] protected MonsterData _monsterData;
    [SerializeField] protected Animator _animator;
    
    public void Awake()
    {
        if(_targetPlayer == null) _targetPlayer = GameManager.Instance.CurrentPlayer;
        if (_monsterData == null) _monsterData = GetComponent<MonsterData>();
        if (_animator == null) _animator = GetComponentInChildren<Animator>();
    }

    public abstract void StartAttack();
}
