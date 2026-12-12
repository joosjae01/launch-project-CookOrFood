using System;
using UnityEngine;

public class HealthShard : MonoBehaviour, ICollectable, IPoolable
{
    [SerializeField] private int _healthAmount;

    [SerializeField] private float _magnetDistance;
    [SerializeField] private float _gainDistance;
    
    [SerializeField] private float _moveSpeed;

    [field: SerializeField] public string Name { get; set; }
    [field: SerializeField] public float DropRate { get; set; }
    public bool CanCollect { get; set; }

    public GameObject GameObject { get => gameObject; }
    public ObjectPool Source { get; set; }
    private PlayerData _playerData;

    [field: SerializeField] public PoolableType Type { get; set; }

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    private void FixedUpdate() => CheckDistance();

    private void CheckDistance()
    {
        if (!CanCollect) return;

        float distance = Vector3.Distance(transform.position, _playerData.transform.position);

        if(distance <= _magnetDistance)
        {
            Vector3 moveTo = _playerData.transform.position - transform.position;
            transform.Translate(moveTo * _moveSpeed * Time.deltaTime);
        }

        if(_gainDistance >= distance)
        {
            Collect();
            ReturnToPool();
        }
    }    

    private void OnEnable()
    {
        if(_playerData == null) _playerData = ServiceLocator.Get<PlayerData>();

        CanCollect = false;
        _playerData.CurrentHealth.AddListener(CheckPlayerHealth);
        CheckPlayerHealth(_playerData.CurrentHealth.Value);
    }

    private void OnDisable()
    {
        if (_playerData == null) return;
        _playerData.CurrentHealth.RemoveListener(CheckPlayerHealth);
    }

    private void CheckPlayerHealth(int health)
    {
        if (health < _playerData.MaxHealth.Value)
        {
            CanCollect = true;
        }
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
