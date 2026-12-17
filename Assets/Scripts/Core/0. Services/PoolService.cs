using System.Collections.Generic;
using UnityEngine;

public class PoolService : MonoBehaviour, IPoolService
{
    [SerializeField] private PoolableDataSO _dataSO;
    private Dictionary<GameObject, ObjectPool> _pool = new();

    private void Awake()
    {
        RegisterService();
    }

    private void Start()
    {
        Init();
    }

    private void OnDestroy()
    {
        UnregisterService();
    }

    public void Init()
    {
        foreach (PoolContext context in _dataSO.GetContexts()) CreatePool(context);
    }

    public void CreatePool(PoolContext context)
    {
        if (_pool.ContainsKey(context.Prefab)) return;

        GameObject root = new GameObject(context.Prefab.name);
        root.transform.parent = transform;
        ObjectPool tempPool = new(context.Count);

        for (int i = 0; i < context.Count; i++)
        {
            IPoolable tempObject = Instantiate(context.Prefab, root.transform).GetComponent<IPoolable>();

            tempObject.Source = tempPool;
            tempObject.GameObject.SetActive(false);
            tempPool.Push(tempObject);
        }

        _pool[context.Prefab] = tempPool;
    }

    public void Push(IPoolable poolable)
    {
        poolable.ReturnToPool();
    }

    public IPoolable Take(GameObject prefab)
    {
        if (!_pool.ContainsKey(prefab)) return null;
        return _pool[prefab].Take();
    }

    private void RegisterService()
    {
        ServiceLocator.Register<IPoolService>(this);
    }

    private void UnregisterService()
    {
        ServiceLocator.Unregister<IPoolService>(this);
    }
}
