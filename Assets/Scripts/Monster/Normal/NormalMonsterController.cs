using UnityEngine;

public class NormalMonsterController : MonsterController
{

    private void Start() => Init();
    
    private void Init()
    {
        _player = ServiceLocator.Get<PlayerController>();
        _behaviorAgent.SetVariableValue("player", _player.transform);
        _behaviorAgent.SetVariableValue("attackType", _attackType);
        _behaviorAgent.SetVariableValue("moveSpeed", Data.Speed);
        _behaviorAgent.SetVariableValue("attackRange", Data.AttackRange);
        _behaviorAgent.SetVariableValue("attackCoolTime", Data.AttackCoolTime);
    }
}
