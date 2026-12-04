using System;
using UnityEngine;

public class TemporaryVFX : MonoBehaviour
{
    private ParticleSystem _particleSystem;
    private PoolService _poolService;
    private float _elapsedTime;

    private void OnEnable()
    {
        _particleSystem = GetComponent<ParticleSystem>();
    }

    private void Update()
    {
        /*if (!_particleSystem.isPlaying)
        {
            Debug.Log($"파티클 시스템 종료됨");
            Debug.Log(_particleSystem.main.duration);
            transform.gameObject.SetActive(false);
        }*/
    }

    /*private void OnParticleSystemStopped()
    {
        transform.gameObject.SetActive(false);
    }*/
}
