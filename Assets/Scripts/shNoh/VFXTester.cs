using UnityEngine;
using UnityEngine.InputSystem;

public class VFXTester : MonoBehaviour
{
    [SerializeField] private InputActionReference _windInput;
    [SerializeField] private InputActionReference _levelUpInput;
    [SerializeField] private InputActionReference _burningInput;
    [SerializeField] private InputActionReference _stopBurningInput;
    [SerializeField] private GameObject _windVFXPrefab;
    [SerializeField] private GameObject _levelUpVFXPrefab;
    [SerializeField] private GameObject _burningVFXPrefab;
    IEffectService _effectService;

    private void OnEnable()
    {
        BindEnableInputs();
        BindInputActions();
    }
    
    void Start()
    {
        _effectService = ServiceLocator.Get<IEffectService>();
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
        _stopBurningInput.action.Enable();
    }

    private void BindDisableInputs()
    {
        _windInput.action.Disable();
        _levelUpInput.action.Disable();
        _burningInput.action.Disable();
        _stopBurningInput.action.Disable();
    }

    private void BindInputActions()
    {
        _windInput.action.performed += OnRequestWind;
        _levelUpInput.action.performed += OnRequestLevelUp;
        _burningInput.action.performed += OnRequestBurning;
        _stopBurningInput.action.performed += OnStopBurning;
    }

    private void UnbindInputActions()
    {
        _windInput.action.performed -= OnRequestWind;
        _levelUpInput.action.performed -= OnRequestLevelUp;
        _burningInput.action.performed -= OnRequestBurning;
        _stopBurningInput.action.performed -= OnStopBurning;
    }

    private void OnRequestWind(InputAction.CallbackContext ctx)
    {
        Debug.Log("테스터 : 타격 효과 요청");
        _effectService.PlayInstantVFX(_windVFXPrefab, transform.position);
    }

    private void OnRequestLevelUp(InputAction.CallbackContext ctx)
    {
        Debug.Log("테스터 : 레벨업 효과 요청");
        _effectService.PlayAura(_levelUpVFXPrefab, transform);
    }

    private void OnRequestBurning(InputAction.CallbackContext ctx)
    {
        Debug.Log($"테스터 : 화상 효과 요청");
        _effectService.PlayAura(_burningVFXPrefab, transform);
    }

    private void OnStopBurning(InputAction.CallbackContext ctx)
    {
        Debug.Log("테스터 : 화상 효과 종료 요청");
        _effectService.StopAura(_burningVFXPrefab, transform);
    }
}
