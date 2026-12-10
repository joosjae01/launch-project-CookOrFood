using System.Collections.Generic;
using UnityEngine;

public abstract class CombatStageBase : StageBase
{
    protected IPoolable Monster;
    protected List<GameObject> MonsterList = new();
    
    public Transform[] MonsterSpawnPoints;
    public override StageType StageType { get; }

    private void OnEnable()
    {
        //MonsterList = StageManager.Instance.GetMonsterList().MonsterList;
    }

    protected abstract void CombatStageEnter();
    protected abstract void CombatStageExit();
    protected abstract void SpawnMonster();
    protected abstract void MonsterDead(MonsterController monster);
    
    public override void Enter() => CombatStageEnter();

    public override void Exit() => CombatStageExit();

}
