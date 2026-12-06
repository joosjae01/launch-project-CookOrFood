using System.Collections;
using UnityEngine;

public class BurgerAttack : AttackBase
{
    private const float JumpDuration = 1f;
    
    [SerializeField] private MonsterProjectile _projectilePrefab;
    [SerializeField] private int _shootCount;
    [SerializeField] private int _jumpDamage;
    [SerializeField] private int _projectileDamage;

    private IPoolable _temp;
    private IPoolService _poolService;
    private BossBurgerController _controller;
    private Vector3 _muzzlePoint;
    private Vector3 _lastPlayerPos;

    public int JumpDamage => _jumpDamage;
    
    // ---------- Private Method ----------
    
    private IEnumerator BezierCurveJump()
    {
        transform.LookAt(_targetPlayer.transform);
        _lastPlayerPos = _targetPlayer.transform.position;
        
        Vector3 start = transform.position;
        Vector3 end = _lastPlayerPos;
        Vector3 jumpPoint = new Vector3((end.x + start.x) / 2, 10f, (end.z + start.z) / 2);

        float t = 0;
        
        while (t < 1f)
        {
            Vector3 p4 = Vector3.Lerp(start, jumpPoint, t);
            Vector3 p5 = Vector3.Lerp(jumpPoint, end, t);
            
            transform.position = Vector3.Lerp(p4, p5, t);
            
            t += Time.deltaTime / JumpDuration;
            yield return null;
        }
        
        _muzzlePoint = new Vector3(transform.position.x, transform.position.y + 0.8f, transform.position.z);

        if (_poolService == null)
        {
            _poolService = ServiceLocator.Get<IPoolService>();
        }
        
        for (int i = 0; i < _shootCount; i++)
        {
            _temp = _poolService.Take(_projectilePrefab.GameObject);
            _temp.GameObject.transform.position = _muzzlePoint;
            _temp.GameObject.transform.rotation =
                Quaternion.Euler(0, i * (360 / _shootCount) + transform.rotation.eulerAngles.y, 0);

            MonsterProjectile projectile = _temp.GameObject.GetComponent<MonsterProjectile>();

            projectile.Damage = _projectileDamage;

            projectile.moveDir = projectile.gameObject.transform.forward;
        }

        IsAttacking = false;
    }
    
    // ---------- Public Method ----------
    
    public override void StartAttack()
    {
        IsAttacking = true;
        
        _controller = _monster.GameObject.GetComponent<BossBurgerController>();
        
        _controller.Animator.SetTrigger("Attack");
        
        if(_targetPlayer == null) _targetPlayer = ServiceLocator.Get<PlayerController>();
        transform.LookAt(_targetPlayer.transform);
        _lastPlayerPos = _targetPlayer.transform.position;
    }

    public void OnJumpStart()
    {
        StartCoroutine(BezierCurveJump());
    }
}
