using System.Collections.Generic;
using UnityEngine;

public class TrophySpawner : MonoBehaviour
{
    [SerializeField] private MonsterData _monsterData;
    [SerializeField] private List<GameObject> _trophies = new();

    private IPoolable _temp;
    private ICollectable _collectable;
    private IPoolService _poolService;
    private int _randomRange;
    

    private void Awake() => CacheComponent();
    private void Start()
    {
        _poolService = ServiceLocator.Get<IPoolService>();
    }
    private void OnEnable() => BindEvent();
    private void OnDisable() => UnBindEvent();

    private void SpawnTrophies(MonsterController monster)
    {
        foreach(GameObject trophy in _trophies) SpawnTrophy(trophy);
    }

    private void SpawnTrophy(GameObject trophy)
    {
        _randomRange = Random.Range(0, 10);
        if(_randomRange <= _collectable.DropRate * 10)
        {
            _temp = _poolService.Take(trophy);

            if (_temp == null) return;

            _temp.GameObject.transform.position = transform.position;
        }
    }

    private void BindEvent() => _monsterData.OnKilled += SpawnTrophies;
    private void UnBindEvent() => _monsterData.OnKilled -= SpawnTrophies;
    private void CacheComponent() => _monsterData = GetComponent<MonsterData>();
}
