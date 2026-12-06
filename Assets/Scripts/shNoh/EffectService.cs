using UnityEngine;
using System.Collections.Generic;

public class EffectService : MonoBehaviour, IEffectService
{
    private Dictionary<AuraVFXData, IPoolable> _takedPrefabs;
    private IPoolService _poolService;

    private void Awake()
    {
        _takedPrefabs = new();
        ServiceLocator.Register<IEffectService>(this);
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
        AuraVFXData tempData = new AuraVFXData(prefab, target);
        if (_takedPrefabs.ContainsKey(tempData))
        {
            return;
        }
        IPoolable tempObject = _poolService.Take(prefab);
        tempObject.GameObject.GetComponent<AuraVFX>().Target = target;
        _takedPrefabs.Add(tempData, tempObject);
    }

    public void StopAura(GameObject prefab, Transform target)
    {
        AuraVFXData tempData = new AuraVFXData(prefab, target);
        if (!_takedPrefabs.ContainsKey(tempData))
        {
            return;
        }
        _takedPrefabs[tempData].ReturnToPool();
        _takedPrefabs.Remove(tempData);
    }
}