using System;
using UnityEngine;

public class TemporaryVFX : MonoBehaviour, IPoolable
{
    private ParticleSystem _particleSystem;

    private void Awake()
    {
        _particleSystem = GetComponent<ParticleSystem>();
    }

    private void Update()
    {
        // 일시적 VFX가 재생 종료되면 풀로 되돌아간다
        if (_particleSystem.isPlaying)
        {
            return;
        }
        
        ReturnToPool();
    }
    
    public GameObject GameObject { get => gameObject; }
    public ObjectPool Source { get; set; }

    public void ReturnToPool()
    {
        Source.Push(this);
    }
}
