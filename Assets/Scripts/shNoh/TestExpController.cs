using UnityEngine;
using UnityEngine.InputSystem;

public class TestExpController : MonoBehaviour
{
    [SerializeField] private InputActionReference _expAddInput;
    [SerializeField] private float _testExp;
    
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
        Debug.Log($"플레이어 경험치 : {_playerData.CurrentExp.Value}");
        _playerData.CurrentExp.Value += _testExp;
        Debug.Log($"경험치 추가함 : {_playerData.CurrentExp.Value}");
    }
}
