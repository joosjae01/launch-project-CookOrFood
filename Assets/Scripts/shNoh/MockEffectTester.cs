using UnityEngine;
using UnityEngine.InputSystem;

public class MockEffectTester : MonoBehaviour
{
    [SerializeField] private InputActionReference _windInput;
    [SerializeField] private InputActionReference _levelUpInput;
    [SerializeField] private GameObject _windVFXPrefab;
    [SerializeField] private GameObject _levelUpVFXPrefab;
    MockEffectService _effectService;

    private void OnEnable()
    {
        _windInput.action.Enable();
        _levelUpInput.action.Enable();
        _windInput.action.performed += OnRequestWind;
        _levelUpInput.action.performed += OnRequestLevelUp;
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
        _windInput.action.performed -= OnRequestWind;
        _levelUpInput.action.performed -= OnRequestLevelUp;
        _levelUpInput.action.Disable();
        _windInput.action.Disable();
    }

    private void OnRequestWind(InputAction.CallbackContext ctx)
    {
        _effectService.PlayInstantVFX(_windVFXPrefab, transform.position);
    }

    private void OnRequestLevelUp(InputAction.CallbackContext ctx)
    {
        _effectService.PlayInstantVFX(_levelUpVFXPrefab, transform.position);
    }
}
