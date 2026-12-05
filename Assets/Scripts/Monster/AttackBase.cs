using System;
using UnityEngine;

public abstract class AttackBase : MonoBehaviour
{
    [SerializeField] protected PlayerController _targetPlayer;
    [SerializeField] protected MonsterController _monsterController;
    
    public void Awake()
    {
        _monsterController = GetComponent<MonsterController>();
    }

    public void Start()
    {
        _targetPlayer = ServiceLocator.Get<PlayerController>();
    }
    

    public abstract void StartAttack();
}
