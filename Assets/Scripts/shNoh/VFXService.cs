using UnityEngine;
using System.Collections.Generic;

public class VFXService : MonoBehaviour, IVFXService
{
    // 객체(키), VFX 집합(값)을 가지는 딕셔너리
    private Dictionary<Transform, HashSet<GameObject>> _currentTargets = new ();
    // 해당 코드에서 IPoolService를 다룸
    private IPoolService _poolService;

    private void Awake()
    {
        // 서비스 로케이터에 해당 클래스를 등록한다
        ServiceLocator.Register<VFXService>(this);
    }

    private void Start()
    {
        // IPoolService로 PoolService내 프로퍼티를 가져와 쓸 수 있게 한다
        _poolService = ServiceLocator.Get<IPoolService>();
    }
    
    // 일시적 VFX를 요청 객체 위치에 꺼낸다
    public void PlayTemporaryVFX(GameObject prefab, Vector3 position)
    {
        _poolService.Take(prefab).GameObject.transform.position = position;
    }

    // 지속형 VFX를 요청 객체의 자식 오브젝트로 넣는다
    public void PlayContinuousVFX(GameObject prefab, Transform target)
    {
        // 요청 객체가 VFX 목록을 가지고 있는 경우
        if (_currentTargets.ContainsKey(target))
        {
            // 해당 객체가 요청할 VFX를 이미 가지고 있는 경우
            if (_currentTargets[target].Contains(prefab))
            {
                // 반환한다
                return;
            }
            
            // 가지고 있지 않은 경우 해당 객체의 요청 목록에 VFX를 추가한다
            ContinuousVFXData temp = new();
            _currentTargets[target].Add(prefab);
            GameObject takedPrefab = _poolService.Take(prefab).GameObject;
            takedPrefab.transform.SetParent(target);
            takedPrefab.transform.position = target.position;
        }
        // 요청 객체의 VFX목록이 딕셔너리에 없는 경우
        else
        {
            // 임시 목록을 만들고 요청 객체의 VFX 목록에 깊은 복사한다
            HashSet<GameObject> temp = new();
            temp.Add(prefab);

            _currentTargets[target] = temp;
            GameObject takedPrefab = _poolService.Take(prefab).GameObject;
            takedPrefab.transform.SetParent(target);
            takedPrefab.transform.position = target.position;
        }
    }

    // 지속형 VFX를 다시 오브젝트 풀로 되돌린다
    public void StopContinuousVFX(GameObject prefab, Transform target)
    {
        if (_currentTargets.ContainsKey(target))
        {
            if (_currentTargets[target].Contains(prefab))
            {
                _currentTargets[target].Remove(prefab);
                
                return;
            }
        }
        else
        {
            
        }
    }
}
