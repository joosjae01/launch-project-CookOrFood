using System.Collections.Generic;

public class ObjectPool
{
    private Stack<IPoolable> _pool;
    private int _currentCount;
    private int _size;

    public ObjectPool(int size)
    {
        _size = size;
        _pool = new(_size);
    }

    public IPoolable Take()
    {
        if (_currentCount == 0) return null;

        IPoolable temp = _pool.Pop();
        temp.GameObject.SetActive(true);
        _currentCount--;

        return temp;
    }

    public void Push(IPoolable pool) {
        if (_currentCount == _size) return;

        pool.GameObject.SetActive(false);
        _pool.Push(pool);
        _currentCount++;
    }
}
