using UnityEngine;
using UnityEngine.InputSystem;

public class VFXTester : MonoBehaviour
{
    [SerializeField] private InputActionReference _windInput;
    [SerializeField] private InputActionReference _levelUpInput;
    [SerializeField] private InputActionReference _burningInput;
    [SerializeField] private GameObject _windVFXPrefab;
    [SerializeField] private GameObject _levelUpVFXPrefab;
    [SerializeField] private GameObject _burningVFXPrefab;
    VFXService _effectService;

    private void OnEnable()
    {
        BindEnableInputs();
        BindInputActions();
    }
    
    void Start()
    {
        _effectService = ServiceLocator.Get<VFXService>();
    }

    private void OnDisable()
    {
        UnbindInputActions();
        BindDisableInputs();
    }

    private void BindEnableInputs()
    {
        _windInput.action.Enable();
        _levelUpInput.action.Enable();
        _burningInput.action.Enable();
    }

    private void BindDisableInputs()
    {
        _windInput.action.Disable();
        _levelUpInput.action.Disable();
        _burningInput.action.Disable();
    }

    private void BindInputActions()
    {
        _windInput.action.performed += OnRequestWind;
        _levelUpInput.action.performed += OnRequestLevelUp;
        _burningInput.action.performed += OnRequestBurning;
    }

    private void UnbindInputActions()
    {
        _windInput.action.performed -= OnRequestWind;
        _levelUpInput.action.performed -= OnRequestLevelUp;
        _burningInput.action.performed -= OnRequestBurning;
    }

    private void OnRequestWind(InputAction.CallbackContext ctx)
    {
        _effectService.PlayTemporaryVFX(_windVFXPrefab, transform.position);
    }

    private void OnRequestLevelUp(InputAction.CallbackContext ctx)
    {
        _effectService.PlayContinuousVFX(_levelUpVFXPrefab, transform);
    }

    private void OnRequestBurning(InputAction.CallbackContext ctx)
    {
        _effectService.PlayContinuousVFX(_burningVFXPrefab, transform);
    }
}
