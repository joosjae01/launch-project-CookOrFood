using UnityEngine;

public class ChiliRangeAttack : AttackBase
{
    [SerializeField] private MonsterProjectile _projectilePrefab;
    [SerializeField] private Transform _muzzlePoint;
    
    private IPoolable _temp;
    private IPoolService _poolService;
    
    public override void StartAttack()
    {
        _monsterController.Animator.SetTrigger("Attack");
        if(_poolService == null)
        {
            _poolService = ServiceLocator.Get<IPoolService>();
        }
        _temp = _poolService.Take(_projectilePrefab.gameObject);
        _temp.GameObject.transform.position = _muzzlePoint.position;
        _temp.GameObject.transform.rotation = _muzzlePoint.rotation;

        IDelayService delayService = ServiceLocator.Get<IDelayService>();

        delayService.Run(0.3f, () =>
        {
            _temp = PoolManager.Instance.Take(_projectilePrefab.PoolableType);
            _temp.GameObject.transform.position = _muzzlePoint.position;
            _temp.GameObject.transform.rotation = _muzzlePoint.rotation;

            if (!_temp.GameObject.TryGetComponent(out MonsterProjectile projectile)) return;
        
            projectile.Damage = _monsterController.Data.Damage;
            Vector3 dir = (_targetPlayer.transform.position - transform.position).normalized;
            
            projectile.moveDir = new Vector3(dir.x, 0, dir.z);
        });
        
    }
}
