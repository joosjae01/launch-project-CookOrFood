using UnityEngine;

public interface IPoolService
{
    public void CreatePool(PoolContext context);
    public IPoolable Take(GameObject prefab);
    public void Push(IPoolable poolable);
}