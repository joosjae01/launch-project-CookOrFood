using System;
using System.Collections.Generic;
using UnityEngine;

public class MockEffectService : MonoBehaviour, IEffectService
{
    private Dictionary<Transform, HashSet<GameObject>> _currentTargets = new();
    private IPoolService _poolService;

    private void Awake()
    {
        ServiceLocator.Register<MockEffectService>(this);
    }

    private void Start()
    {
        _poolService = ServiceLocator.Get<IPoolService>();
    }

    public void PlayInstantVFX(GameObject prefab, Vector3 position)
    {
        Debug.Log($"{name} : {prefab.name} 효과, {position}에서 부름");
        _poolService.Take(prefab);
    }

    public void PlayAura(GameObject prefab, Transform target)
    {
        if (_currentTargets.ContainsKey(target))
        {
            if (_currentTargets[target].Contains(prefab))
            {
                Debug.Log($"{name} : {prefab.name} 효과, {target.name}가 이미 적용 중");
                return;
            }

            _currentTargets[target].Add(prefab);
            Debug.Log($"{name} : {prefab.name} 효과, {target.name}에 적용");
        }
        else
        {
            HashSet<GameObject> temp = new();
            temp.Add(prefab);

            _currentTargets[target] = temp;
            Debug.Log($"{name} : {prefab.name} 효과, {target.name}에 적용");
        }
    }

    public void StopAura(GameObject prefab, Transform target)
    {
        if (_currentTargets.ContainsKey(target))
        {
            if (_currentTargets[target].Contains(prefab))
            {
                _currentTargets[target].Remove(prefab);
                Debug.Log($"{name} : {prefab.name} 효과, {target.name}에서 삭제");
                return;
            }
        }
        else
        {

        }
    }
}
