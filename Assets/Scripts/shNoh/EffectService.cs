using UnityEngine;
using System.Collections.Generic;

public class EffectService : MonoBehaviour, IEffectService
{
    private Dictionary<Transform, HashSet<GameObject>> _currentTargets = new ();
    private IPoolService _poolService;

    private void Awake()
    {
        ServiceLocator.Register<EffectService>(this);
    }

    private void Start()
    {
        _poolService = ServiceLocator.Get<IPoolService>();
    }
    
    
    public void PlayInstantVFX(GameObject prefab, Vector3 position)
    {
        _poolService.Take(prefab).GameObject.transform.position = position;
    }

    public void PlayAura(GameObject prefab, Transform target)
    {
    }

    public void StopAura(GameObject prefab, Transform target)
    {
    }
}
