using UnityEngine;
using Random = UnityEngine.Random;

public class TutorialStage : CombatStageBase
{ 
    public override StageType StageType { get => StageType.Tutorial; }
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

        for (int i = 0; i < MonsterSpawnPoints.Count; i++)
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
        Debug.Log($"남은 몬스터 수 : {RemainMonsterList.Count}");

        if (RemainMonsterList.Count == 0)
        {
            ClearStage();
            StageManager.Instance.CombatStageIndex++;
            Debug.Log($"CombatStageIndex : {StageManager.Instance.CombatStageIndex}");
        }
    }
}
