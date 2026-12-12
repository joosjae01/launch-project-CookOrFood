using UnityEngine;
using System.Collections.Generic;

public class EffectService : MonoBehaviour, IEffectService
{
    private Dictionary<AuraVFXData, IPoolable> _takedPrefabs = new();
    private IPoolService _poolService;

    private void Awake() => RegisterService();
    private void Start() => GetServices();
    private void OnDestroy() => UnregisterService();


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

    public void StopAura(Transform target)
    {
        List<AuraVFXData> tempList = new();

        foreach(KeyValuePair<AuraVFXData, IPoolable> pair in _takedPrefabs)
        {
            if(pair.Key.Target == target) tempList.Add(pair.Key);
        }

        foreach(AuraVFXData data in tempList)
        {
            StopAura(data.Prefab, target);
        }
    }

    private void GetServices()
    {
        _poolService = ServiceLocator.Get<IPoolService>();
    }

    private void RegisterService()
    {
        ServiceLocator.Register<IEffectService>(this);
    }

    private void UnregisterService()
    {
        ServiceLocator.Unregister<IEffectService>(this);
    }
}