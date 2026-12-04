using UnityEngine;
using UnityEngine.InputSystem;

public class MockEffectTester : MonoBehaviour
{
    [SerializeField] private InputActionReference _vfxInput;
    [SerializeField] private GameObject _prefab;
    MockEffectService _effectService;

    private void OnEnable()
    {
        _vfxInput.action.Enable();
        _vfxInput.action.performed += OnRequestVFX;
    }
    
    void Start()
    {
        _effectService = ServiceLocator.Get<MockEffectService>();
    }

    // Update is called once per frame
    void Update()
    {
        //_effectService.PlayInstantVFX(gameObject, transform.position);
        //_effectService.PlayAura(_prefab, transform);
        //_effectService.StopAura(_prefab, transform);
    }

    private void OnDisable()
    {
        _vfxInput.action.Disable();
        _vfxInput.action.performed -= OnRequestVFX;
    }

    private void OnRequestVFX(InputAction.CallbackContext ctx)
    {
        _effectService.PlayInstantVFX(_prefab, transform.position);
    }
}
