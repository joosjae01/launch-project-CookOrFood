using UnityEngine;
using UnityEngine.AI;

public class NormalMonsterController : MonsterController
{

    private void Start() => Init();
    
    private void Init()
    {
        if (_navMeshAgent == null) _navMeshAgent = GetComponent<NavMeshAgent>();
        
        _player = ServiceLocator.Get<PlayerController>();
        _behaviorAgent.enabled = true;
        _behaviorAgent.SetVariableValue("player", _player.transform);
        _behaviorAgent.SetVariableValue("attackType", _attackType);
        _behaviorAgent.SetVariableValue("moveSpeed", Data.Speed);
        _behaviorAgent.SetVariableValue("attackRange", Data.AttackRange);
        _behaviorAgent.SetVariableValue("attackCoolTime", Data.AttackCoolTime);
    }
}
