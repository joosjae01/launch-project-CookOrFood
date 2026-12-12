using UnityEditor.SceneManagement;
using UnityEngine;

public class BossStage : CombatStageBase
{
    public override StageType StageType { get => StageType.Boss; }
    private IPoolService _poolService;
    
    protected override void CombatStageEnter()
    {
        SpawnMonster();
        StageManager.Instance.OnBossStageEntered?.Invoke(RemainMonsterList[0]);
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

            monster.transform.position = MonsterSpawnPoints[i].position;
            monster.gameObject.SetActive(true);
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
            StageManager.Instance.CombatStageIndex++;
            StageManager.Instance.OnBossDead?.Invoke();
        }
    }
    
}
