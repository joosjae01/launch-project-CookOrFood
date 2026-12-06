using UnityEngine;
using System.Collections.Generic;

public class EffectService : MonoBehaviour, IEffectService
{
    private Dictionary<ContinuousVFXData, IPoolable> _takedPrefabs;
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
        ContinuousVFXData tempData = new ContinuousVFXData();
        tempData.prefab = prefab;
        tempData.target = target;
        if (_takedPrefabs.ContainsKey(tempData))
        {
            return;
        }
        IPoolable tempObject = _poolService.Take(prefab);
        tempObject.GameObject.GetComponent<ContinuousVFX>().Target = target;
        _takedPrefabs.Add(tempData, tempObject);
        Debug.Log($"요청한 프리팹 : {prefab.name}");
        Debug.Log($"생성한 프리팹 복사본 : {tempObject.GameObject.name}");
        Debug.Log($"사전에 저장한 값은 : {_takedPrefabs[tempData].GameObject.name}");
    }

    public void StopAura(GameObject prefab, Transform target)
    {
        ContinuousVFXData tempData = new ContinuousVFXData();
        tempData.prefab = prefab;
        tempData.target = target;
        if (!_takedPrefabs.ContainsKey(tempData))
        {
            return;
        }
        _takedPrefabs[tempData].ReturnToPool();
        _takedPrefabs.Remove(tempData);
    }
}