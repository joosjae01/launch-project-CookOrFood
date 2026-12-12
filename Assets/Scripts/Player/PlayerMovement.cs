using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    
    private PlayerData _playerData;
    private Vector3 _moveDirection;
    private Rigidbody _rigidbody;
    private IGameService _gameService;

    private void Awake()
    {
        CacheComponents();
    }
    
    private void OnEnable()
    {
        _moveAction.action.Enable();
    }

    private void Start()
    {
        BindInputActions();
        _playerData = ServiceLocator.Get<PlayerData>();
        _gameService = ServiceLocator.Get<IGameService>();
    }

    private void FixedUpdate()
    {
        PlayerMove();
    }
    
    private void OnDisable()
    {
        UnbindInputActions();
    }

    private void BindInputActions()
    {
        _moveAction.action.performed += OnMove;
        // _moveAction.action.canceled += OnMove;
        _moveAction.action.canceled += OnStopMove;
    }

    private void UnbindInputActions()
    {
        _moveAction.action.performed -= OnMove;
        // _moveAction.action.canceled -= OnMove;
        _moveAction.action.canceled -= OnStopMove;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        PlayerRotate(); // 이 식을 아래로 내리면 버튼을 땠을 때 플레이어가 위를 강제로 처다보게 됩니다.
        _moveDirection = new Vector3(ctx.ReadValue<Vector2>().x, 0, ctx.ReadValue<Vector2>().y).normalized;
        _playerData.CurrentState.Value = PlayerState.Move;
    }

    private void OnStopMove(InputAction.CallbackContext ctx)
    {
        PlayerRotate();
        _moveDirection = Vector3.zero;
        _playerData.CurrentState.Value = PlayerState.Idle;
    }

    private void PlayerMove()
    {
        if (!_playerData.CanMove)
        {
            _moveDirection = Vector3.zero;
        }
        _rigidbody.linearVelocity = (_moveDirection * _playerData.Speed);
    }

    private void PlayerRotate()
    {
        if (_moveDirection == Vector3.zero || !_playerData.CanMove || _gameService.IsPaused) return;

        transform.forward  = _moveDirection;
    }
    
    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
}
