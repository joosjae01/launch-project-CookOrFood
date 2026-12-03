using UnityEngine;
using UnityEngine.InputSystem;

public class TestPoolController : MonoBehaviour
{
    [SerializeField] private InputActionReference _spaceInput;
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private MonsterController _monster;
    [SerializeField] private GameObject _prefab;

    private IPoolService _poolService;

    private void Awake()
    {
        _spaceInput.action.Enable();
        _spaceInput.action.performed += OnPressed;
    }

    private void Start()
    {
        _poolService = ServiceLocator.Get<IPoolService>();
    }

    private void OnPressed(InputAction.CallbackContext context)
    {
        _playerData.CurrentHealth.Value -= 10;
        IPoolable poolable = _poolService.Take(_prefab);

        if (poolable == null) return;

        poolable.GameObject.transform.SetPositionAndRotation(transform.position, transform.rotation);
    }
}
