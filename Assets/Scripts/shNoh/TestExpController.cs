using UnityEngine;
using UnityEngine.InputSystem;

public class TestExpController : MonoBehaviour
{
    [SerializeField] private InputActionReference _expAddInput;
    
    private PlayerData _playerData;

    private void OnEnable()
    {
        _expAddInput.action.Enable();
        _expAddInput.action.performed += OnAddExp;
    }

    private void Start()
    {
        _playerData = ServiceLocator.Get<PlayerData>();
    }

    private void OnDisable()
    {
        _expAddInput.action.performed -= OnAddExp;
        _expAddInput.action.Disable();
    }

    private void OnAddExp(InputAction.CallbackContext ctx)
    {
        _playerData.CurrentExp.Value += 20.0f;
    }
}
