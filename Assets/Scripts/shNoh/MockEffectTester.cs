using UnityEngine;

public class MockEffectTester : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    IEffectService _effectService;
    void Start()
    {
        _effectService = ServiceLocator.Get<IEffectService>();
    }

    // Update is called once per frame
    void Update()
    {
        _effectService.PlayInstantVFX(gameObject, transform.position);
        _effectService.PlayAura(_prefab, transform);
        _effectService.StopAura(_prefab, transform);
    }
}
