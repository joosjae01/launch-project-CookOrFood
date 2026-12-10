using System;
using Unity.VisualScripting;
using UnityEngine;

public class ExpShard : MonoBehaviour, ICollectable, IPoolable
{
    [SerializeField] private float _expAmount;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _distance;
    [SerializeField] protected TrailRenderer _trailRenderer;
    [field : SerializeField] public string Name {  get; set; }
    [field: SerializeField] public bool CanCollect { get; set; }
    [field: SerializeField] public float DropRate {  get; set; }

    public GameObject GameObject {get => gameObject;}
    public ObjectPool Source { get; set; }
    [field: SerializeField] public PoolableType Type { get; set; }

    [SerializeField] private PlayerData _targetData;
    private Vector3 _moveTo;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if(_targetData == null) _targetData = ServiceLocator.Get<PlayerData>();
        CanCollect = false;

        _trailRenderer.emitting = false;
        _trailRenderer.Clear();
    }

    public void Update()
    {
        if (CanCollect)
        {
            MoveToPlayer();
        }
    }

    private void OnDisable()
    {
        CanCollect = false;
    }

    public void CheckCanCollect()
    {
        CanCollect = true;
        _trailRenderer.Clear();
        _trailRenderer.emitting = true;
    }

    public void MoveToPlayer()
    {
        _moveTo = _targetData.transform.position - transform.position;
        transform.Translate(_moveTo * _moveSpeed * Time.deltaTime);
        if(_distance >= Vector3.Distance(_targetData.transform.position, transform.position))
        {
            Collect();
        }
    }

    public void Collect()
    {
        if (_targetData == null) return;

        _targetData.CurrentExp.Value += _expAmount;
        ReturnToPool();
    }

    public void ReturnToPool()
    {
        Source.Push(this);
    }
}
