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
        for (int i = 0; i < MonsterSpawnPoints.Length; i++)
        {
            int rand = Random.Range(0, MonsterList.Count);
            
            Monster = _poolService.Take(MonsterList[rand]);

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
        RemainMonsterList.Remove(monster);

        if (RemainMonsterList.Count == 0)
        {
            ClearStage();
        }
    }
}
