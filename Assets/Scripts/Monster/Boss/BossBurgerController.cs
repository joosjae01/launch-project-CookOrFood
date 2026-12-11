using Unity.Behavior;
using UnityEngine;

public class BossBurgerController : MonsterController
{
    // ---------- Event Method ----------
    
    private void Start() => Init();
    
    // ---------- Private Method ----------

    private void Init()
    {
        _player = ServiceLocator.Get<PlayerController>();
        _behaviorAgent.enabled = true;
        _behaviorAgent.SetVariableValue("Player", _player.transform);
        _behaviorAgent.SetVariableValue("AttackType", _attackType);
        _behaviorAgent.SetVariableValue("AttackCoolTime", Data.AttackCoolTime);
    }
    
    // ---------- Public Method ----------
}
