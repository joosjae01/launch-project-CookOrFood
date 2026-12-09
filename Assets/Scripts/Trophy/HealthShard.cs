using UnityEngine;

public class HealthShard : MonoBehaviour, ICollectable, IPoolable
{
    [SerializeField] private int _healthAmount;
    [SerializeField] private LayerMask _playerLayer;
    [SerializeField] private PlayerData _playerData;

    [field: SerializeField] public string Name { get; set; }
    [field: SerializeField] public bool CanCollect { get; set; }
    [field: SerializeField] public float DropRate { get; set; }

    public GameObject GameObject { get => gameObject; }
    public ObjectPool Source { get; set; }
    [field: SerializeField] public PoolableType Type { get; set; }

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if(_playerData == null)
        {
            _playerData = ServiceLocator.Get<PlayerData>();
        }
        
        CanCollect = false;
        _playerData.CurrentHealth.AddListener(CheckPlayerHealth);
        CheckPlayerHealth(_playerData.CurrentHealth.Value);
    }

    private void OnDisable()
    {
        if (_playerData == null) return;
        _playerData.CurrentHealth.RemoveListener(CheckPlayerHealth);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (CanCollect && _playerLayer.Contains(other))
        {
            Collect();
            ReturnToPool();
        }
    }

    private void CheckPlayerHealth(int health)
    {
        if (health < _playerData.MaxHealth.Value)
        {
            CanCollect = true;
        }
    }

    // TODO : 다음 방으로 넘어가는 이벤트에서, 소환된 체력 조각을 풀로 되돌려야 한다.
    private void CleanShard()
    {
        ReturnToPool();
    }

    public void CheckCanCollect()
    {

    }

    public void Collect()
    {
        if(_playerData.CurrentHealth.Value + _healthAmount > _playerData.MaxHealth.Value)
        {
            _playerData.CurrentHealth.Value = _playerData.MaxHealth.Value;
        }
        else
        {
            _playerData.CurrentHealth.Value += _healthAmount;
        }
    }

    public void ReturnToPool()
    {
        Source.Push(this);
    }
}
