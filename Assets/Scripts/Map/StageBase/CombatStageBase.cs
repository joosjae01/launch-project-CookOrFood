using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public abstract class CombatStageBase : StageBase
{
    protected IPoolable Monster;
    protected SO_StageData _currentStageSO;
    protected List<GameObject> _monsterList = new();
    protected int _monsterCount;
    
    public List<Transform> MonsterSpawnPoints;
    public override StageType StageType { get; }

    private void OnEnable()
    {
        _currentStageSO = StageManager.Instance.GetCurrentStageMonsterSO();
        _monsterList = new List<GameObject>(_currentStageSO.MonsterList);
        _monsterCount = _currentStageSO.MonsterCount;
    }

    private void OnDisable()
    {
        _monsterList.Clear();
    }

    protected abstract void CombatStageEnter();
    protected abstract void CombatStageExit();
    protected abstract void SpawnMonster();
    protected abstract void MonsterDead(MonsterController monster);
    
    public override void Enter() => CombatStageEnter();

    public override void Exit() => CombatStageExit();

}
