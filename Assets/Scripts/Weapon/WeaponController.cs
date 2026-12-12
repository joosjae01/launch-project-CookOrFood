using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveInput;
    [SerializeField] private WeaponData _weaponData;
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private AudioClip _throwSound;

    private ISoundService _soundService;
    private MonsterScanner _scanner;
    private PlayerData _playerData;
    private Vector3 _targetPos;

    private Coroutine _fireRoutine;
    private WaitForSeconds _coolDown;
    

    private void Awake()
    {
        CacheComponenets();
        Register();
    }
    private void Start()
    {
        _playerData = ServiceLocator.Get<PlayerData>();
        _soundService = ServiceLocator.Get<ISoundService>();
        StartFire();
    }
    private void OnEnable()
    {
        BindInput();
        BindEvents();
    }
    private void OnDisable()
    {
        UnBindInput();
        UnbindEvents();
    }
    private void OnDestroy() => Unregister();

    private void OnMove(InputAction.CallbackContext ctx) => StopFire();
    private void OnStopMove(InputAction.CallbackContext ctx) => StartFire();


    private void StartFire()
    {
        if (_fireRoutine != null) return;
        _fireRoutine = StartCoroutine(FireRoutine());
    }

    private void StopFire()
    {
        if (_fireRoutine == null) return;
        StopCoroutine(_fireRoutine);
        _fireRoutine = null;
        _playerData.CurrentState.Value = PlayerState.Idle;
    }

    private IEnumerator FireRoutine()
    {
        while (true)
        {
            yield return _coolDown;
            _playerData.CurrentState.Value = PlayerState.Idle;
            _weaponData.CurrentTarget = _scanner.GetTarget();
            if (_weaponData.CurrentTarget != null)
            {
                _playerData.CurrentState.Value = PlayerState.Attack;
                
                PlayerController player = ServiceLocator.Get<PlayerController>();
                _targetPos = new Vector3(_weaponData.CurrentTarget.transform.position.x, player.transform.position.y, _weaponData.CurrentTarget.transform.position.z);
                FaceTarget(player.transform, _targetPos);

                _weaponData.OnFired?.Invoke(_muzzlePoint, false, _weaponData.Prefab);
                _weaponData.OnLateFire?.Invoke(_muzzlePoint, _weaponData);
                _soundService.PlaySfx(_throwSound);
            }
        }
    }

    private void FaceTarget(Transform player, Vector3 targetPos)
    {
        Vector3 direction = targetPos - player.position;
        direction.y = 0.0f;

        player.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
    }

    private void RefreshCoolDown(float attackSpeed)
    {
        _coolDown = WaitCache.GetWait(1 / attackSpeed);
    }

    private void CacheComponenets()
    {
        _scanner = GetComponent<MonsterScanner>();
        _coolDown = WaitCache.GetWait(1 / _weaponData.AttackSpeed.Value);
    }

    private void Register()
    {
        ServiceLocator.Register<WeaponController>(this);
        ServiceLocator.Register<WeaponData>(_weaponData);
        ServiceLocator.Register<ProjectileData>(_weaponData.ProjectileData);
    }

    private void Unregister()
    {
        ServiceLocator.Unregister<WeaponController>(this);
        ServiceLocator.Unregister<WeaponData>(_weaponData);
        ServiceLocator.Unregister<ProjectileData>(_weaponData.ProjectileData);
    }

    private void BindInput()
    {
        _moveInput.action.Enable();
        _moveInput.action.performed += OnMove;
        _moveInput.action.canceled += OnStopMove;
    }

    private void UnBindInput()
    {
        _moveInput.action.performed -= OnMove;
        _moveInput.action.canceled -= OnStopMove;
    }

    private void BindEvents()
    {
        _weaponData.AttackSpeed.AddListener(RefreshCoolDown);
    }

    private void UnbindEvents()
    {
        _weaponData.AttackSpeed.RemoveListener(RefreshCoolDown);
    }
}
