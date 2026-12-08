using UnityEngine;
using UnityEngine.InputSystem;

public class TouchController : MonoBehaviour
{
    [SerializeField] private InputActionReference _touchInput;
    [SerializeField] private GameObject _prefab;

    private IEffectService _effectService;
    private Vector2 _touchSpace;

    private void OnEnable()
    {
        ActiveInputEvents();
        BindInputEvents();
    }

    private void OnDisable()
    {
        DeactiveInputEvents();
        UnbindInputEvents();
    }

    private void OnTouchInput(InputAction.CallbackContext ctx)
    {
        _touchSpace = ctx.ReadValue<Vector2>();
        _touchSpace = Camera.main.ScreenToWorldPoint(_touchSpace);
        _effectService.PlayInstantVFX(_prefab, _touchSpace);
    }

    private void ActiveInputEvents() => _touchInput.action.Enable();
    private void DeactiveInputEvents() => _touchInput.action.Disable();

    private void BindInputEvents() => _touchInput.action.performed += OnTouchInput;
    private void UnbindInputEvents() => _touchInput.action.performed -= OnTouchInput;
}
