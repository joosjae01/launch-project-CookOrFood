using UnityEngine;
using UnityEngine.InputSystem;

public class TestFadeService : MonoBehaviour
{
    [SerializeField] private InputActionReference _fadeInTestInput;
    [SerializeField] private InputActionReference _fadeOutTestInput;
    [SerializeField] private InputActionReference _fadeInOutTestInput;
    [SerializeField] private float _delay;

    private IFadeService _fadeService;

    private void OnEnable()
    {
        ActiveInputEvents();
        BindInputEvents();
    }

    private void Start()
    {
        _fadeService = ServiceLocator.Get<IFadeService>();
    }

    private void OnDisable()
    {
        DeactiveInputEvents();
        UnbindInputEvents();
    }

    private void FadeIn(InputAction.CallbackContext ctx)
    {
        _fadeService.FadeIn();
    }
    
    private void FadeOut(InputAction.CallbackContext ctx)
    {
        _fadeService.FadeOut();
    }

    private void FadeInOut(InputAction.CallbackContext ctx)
    {
        _fadeService.FadeIn(_delay);
    }

    private void ActiveInputEvents()
    {
        _fadeInTestInput.action.Enable();
        _fadeOutTestInput.action.Enable();
        _fadeInOutTestInput.action.Enable();
    }

    private void DeactiveInputEvents()
    {
        _fadeInTestInput.action.Disable();
        _fadeOutTestInput.action.Disable();
        _fadeInOutTestInput.action.Disable();
    }

    private void BindInputEvents()
    {
        _fadeInTestInput.action.performed += FadeIn;
        _fadeOutTestInput.action.performed += FadeOut;
        _fadeInOutTestInput.action.performed += FadeInOut;
    }

    private void UnbindInputEvents()
    {
        _fadeInTestInput.action.performed -= FadeIn;
        _fadeOutTestInput.action.performed -= FadeOut;
        _fadeInOutTestInput.action.performed -= FadeInOut;
    }
}
