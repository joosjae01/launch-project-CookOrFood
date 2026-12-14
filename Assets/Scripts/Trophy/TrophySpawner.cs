using System.Collections.Generic;
using UnityEngine;

public class TrophySpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> _trophies = new();
    List<ICollectable> _currentTrophies = new();
    List<ExpShard> _expShardList = new();
    List<ExpShard> _tempList = new();
    List<MonsterController> monsters = new();

    private IPoolable _temp;
    private ICollectable _collectable;
    private IPoolService _poolService;
    private int _randomRange;

    private void OnEnable() => BindEvents();
    private void Start() => Init();
    private void Update()
    {
        if(_expShardList.Count == 0)
        {
            PlayerData playerData = ServiceLocator.Get<PlayerData>();
            playerData.CanAnimate = true;
            playerData.CanMove = true;
        }

        foreach (ExpShard shard in _expShardList)
        {
            if (!shard.gameObject.activeSelf) _tempList.Add(shard);
        }

        foreach(ExpShard shard in _tempList)
        {
            _expShardList.Remove(shard);
        }
    }
    private void OnDisable() => UnbindEvents();

    private void OnEntered()
    {
        monsters.Clear();
        CleanTrophies();
        monsters = StageManager.Instance.CurrentStage.RemainMonsterList;

        foreach(MonsterController monster in monsters) monster.Data.OnKilled += SpawnTrophies;
        foreach (MonsterController monster in monsters) monster.Data.OnKilled += OnCleared;
    }

    private void OnCleared(MonsterController monster)
    {
        if(StageManager.Instance.CurrentStage.RemainMonsterList.Count <= 0)
        {
            StageManager.Instance.OnAllMonsterDead?.Invoke();
            
            foreach(ICollectable trophy in _currentTrophies)
            {
                if (trophy is ExpShard)
                {
                    _expShardList.Add(trophy as ExpShard);
                    trophy.CheckCanCollect();
                }
            }

            PlayerData playerData = ServiceLocator.Get<PlayerData>();
            playerData.CanAnimate = false;
            playerData.CanMove = false;
        }
    }

    

    private void CleanTrophies()
    {
        foreach(ICollectable trophy in _currentTrophies)
        {
            if((trophy as IPoolable).GameObject.activeSelf)
            {
                (trophy as IPoolable).ReturnToPool();
            }
        }
        _currentTrophies.Clear();
    }

    private void SpawnTrophies(MonsterController monster)
    {
        foreach(GameObject trophy in _trophies) SpawnTrophy(trophy, monster.transform);
        monster.Data.OnKilled -= SpawnTrophies;
        monster.Data.OnKilled -= OnCleared;
    }

    private void SpawnTrophy(GameObject trophy, Transform monsterPos)
    {
        _randomRange = Random.Range(0, 10);
        _collectable = trophy.GetComponent<ICollectable>();
        if(_randomRange <= _collectable.DropRate * 10)
        {
            _temp = _poolService.Take(trophy);

            if (_temp == null) return;

            _temp.GameObject.transform.position = monsterPos.position;
            _currentTrophies.Add(_temp as ICollectable);
        }
    }

    private void Init()
    {
        _poolService = ServiceLocator.Get<IPoolService>();
    }

    private void BindEvents()
    {
        StageManager.Instance.OnEntered += OnEntered;
    }

    private void UnbindEvents()
    {
        if(StageManager.Instance != null)
        {
            StageManager.Instance.OnEntered -= OnEntered;
        }
    }
}
