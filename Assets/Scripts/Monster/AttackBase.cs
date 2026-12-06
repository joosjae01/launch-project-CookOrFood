using System;
using UnityEngine;

public abstract class AttackBase : MonoBehaviour
{
    [SerializeField] protected PlayerController _targetPlayer;
    protected MonsterController _monster;
    
    public bool IsAttacking { get; protected set; }
    
    public void Awake()
    {
        _monster = GetComponent<MonsterController>();
    }

    public void Start()
    {
        _targetPlayer = ServiceLocator.Get<PlayerController>();
    }
    

    public abstract void StartAttack();
}
