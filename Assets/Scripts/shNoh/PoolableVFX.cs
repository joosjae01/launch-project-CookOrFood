using System;
using UnityEngine;

public class PoolableVFX : MonoBehaviour, IPoolable
{
    public GameObject GameObject { get; }
    public ObjectPool Source { get; set; }
    
    private IDelayService _delayService;

    private void Start()
    {
        _delayService = ServiceLocator.Get<IDelayService>();
    }

    private void OnEnable()
    {
        _delayService.Run(0.5f, () =>
        {
            ReturnToPool();
        });
    }

    public void ReturnToPool()
    {
        
    }
    
    private ParticleSystem _particleSystem;

    private void Temp()
    {
    }
    
    // VFX를 꺼내고 쓰기 위한 방식
    // 1. VFX 오브젝트 풀을 풀 매니저에 만든다.
    // 2. 열거형으로 오브젝트 풀에서 꺼내서 쓴다.
    // 3. VFX를 다시 반납하는 타이밍에 반납식 필요
    // 반납 : VFX를 들고 있는 리스트를 다시 추가
    
    
    // 반응형 반납 형식 (예 : 투사체, 무적 이펙트 등)
    // 투사체의 자식개체로 따라다니다가 부모가 사라질때 OnDisable에서 반납을 하거나,
    // 지속시간이 끝날 때 반납을 하면 될 거 같음
    
    // 자율 반납 형식 (피격 이펙트 등)
    // 본인의 이펙트 재생 시간이 끝나면 알아서 되돌아간다.
}
