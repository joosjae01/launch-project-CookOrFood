using System;
using UnityEngine;

public abstract class AttackBase : MonoBehaviour
{
    [SerializeField] protected PlayerController _targetPlayer;
    [SerializeField] protected MonsterController _monsterController;
    
    public void Awake()
    {
        _targetPlayer = GameManager.Instance.CurrentPlayer;
        _monsterController = GetComponent<MonsterController>();
    }

    public abstract void StartAttack();
}
