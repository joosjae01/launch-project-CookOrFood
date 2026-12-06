using UnityEngine;

public class ChiliRangeAttack : AttackBase
{
    [SerializeField] private MonsterProjectile _projectilePrefab;
    [SerializeField] private Transform _muzzlePoint;
    
    private IPoolable _temp;
    private IPoolService _poolService;
    private MonsterController _controller;
    
    public override void StartAttack()
    {
        IsAttacking = true;
        
        _controller = _monster.GameObject.GetComponent<MonsterController>();
        
        _controller.Animator.SetTrigger("Attack");
        

        IDelayService delayService = ServiceLocator.Get<IDelayService>();

        delayService.Run(0.3f, () =>
        {
            if (_poolService == null)
            {
                _poolService = ServiceLocator.Get<IPoolService>();
            }
            
            _temp = _poolService.Take(_projectilePrefab.gameObject);
            _temp.GameObject.transform.position = _muzzlePoint.position;
            _temp.GameObject.transform.rotation = _muzzlePoint.rotation;

            if (!_temp.GameObject.TryGetComponent(out MonsterProjectile projectile)) return;
        
            projectile.Damage = _controller.Data.Damage;
            Vector3 dir = (_targetPlayer.transform.position - transform.position).normalized;
            
            projectile.moveDir = new Vector3(dir.x, 0, dir.z);
        });

        IsAttacking = false;
    }
}
