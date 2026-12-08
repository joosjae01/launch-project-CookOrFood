using UnityEngine;
using UnityEngine.InputSystem;

public class AnimTester : MonoBehaviour
{
    [SerializeField] private InputActionReference _attackInput;
    [SerializeField] private InputActionReference _idleInput;

    private PlayerData _playerData;

    private void OnEnable()
    {
        _attackInput.action.Enable();
        _idleInput.action.Enable();
    }

    private void Start()
    {
        _playerData = ServiceLocator.Get<PlayerData>();
        _attackInput.action.performed += OnAttack;
        _idleInput.action.performed += OnDie;
    }

    private void OnAttack(InputAction.CallbackContext ctx)
    {
        _playerData.CurrentState.Value = PlayerState.Attack;
    }

    private void OnDie(InputAction.CallbackContext ctx)
    {
        _playerData.CurrentState.Value = PlayerState.Die;
    }
}
