using System;
using UnityEngine;

public abstract class AttackBase : MonoBehaviour
{
    [SerializeField] protected PlayerController _targetPlayer;
    protected IMonster _monster;
    
    public bool IsAttacking { get; protected set; }
    
    public void Awake()
    {
        _monster = GetComponent<IMonster>();
    }

    public void Start()
    {
        _targetPlayer = ServiceLocator.Get<PlayerController>();
    }
    

    public abstract void StartAttack();
}
