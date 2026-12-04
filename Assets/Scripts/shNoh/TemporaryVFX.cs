using System;
using UnityEngine;

public class TemporaryVFX : MonoBehaviour, IPoolable
{
    private ParticleSystem _particleSystem;
    private float _elapsedTime;

    private void OnEnable()
    {
        _particleSystem = GetComponent<ParticleSystem>();
    }

    private void Update()
    {
        if (!_particleSystem.isPlaying)
        {
            Debug.Log($"{name} : 파티클 시스템 종료됨");
            Debug.Log($"{name} : 파티클 시간 {_particleSystem.main.duration} 초");
            ReturnToPool();
        }
    }
    
    public GameObject GameObject { get => gameObject; }
    public ObjectPool Source { get; set; }

    public void ReturnToPool()
    {
        Source.Push(this);
    }

    /*private void OnParticleSystemStopped()
    {
        transform.gameObject.SetActive(false);
    }*/
}
