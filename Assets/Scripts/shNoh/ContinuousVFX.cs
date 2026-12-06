using UnityEngine;

public class ContinuousVFX : MonoBehaviour, IPoolable
{
    public Transform Target;

    private void FixedUpdate()
    {
        if (Target == null)
        {
            return;
        }
        transform.position = Target.position;
    }
    

    public GameObject GameObject
    {
        get => gameObject;
    }
    public ObjectPool Source { get; set; }
    public void ReturnToPool()
    {
        Source.Push(this);
    }
}
