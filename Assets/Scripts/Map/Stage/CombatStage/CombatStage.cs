using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class CombatStage : CombatStageBase
{
    public override StageType StageType { get => StageType.Combat; }
    private IPoolService _poolService;

    protected override void CombatStageEnter()
    {
        SpawnMonster();
    }

    protected override void CombatStageExit()
    {
        
    }

    protected override void SpawnMonster()
    {
        _poolService = ServiceLocator.Get<IPoolService>();
        for (int i = 0; i < _monsterCount; i++)
        {
            int rand = Random.Range(0, _monsterList.Count);
            
            Monster = _poolService.Take(_monsterList[rand]);

            if (!Monster.GameObject.TryGetComponent(out MonsterController monster)) return;
            monster.gameObject.SetActive(true);
            
            if (monster.TryGetComponent(out NavMeshAgent agent))
            {
                agent.Warp(MonsterSpawnPoints[i].position);
            }
            
            Debug.Log(monster.transform.position);
            monster.Data.OnKilled += MonsterDead;
            monster.BehaviorAgent.Restart();
            RemainMonsterList.Add(monster);
        }
    }

    protected override void MonsterDead(MonsterController monster)
    {
        monster.Data.OnKilled -= MonsterDead;
        
        RemainMonsterList.Remove(monster);
        
        if (RemainMonsterList.Count == 0)
        {
            ClearStage();
            StageManager.Instance.CombatStageIndex++;
        }
    }
}
