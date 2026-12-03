using UnityEngine;

public class ChiliRangeAttack : AttackBase
{
    [SerializeField] private MonsterProjectile _projectilePrefab;
    [SerializeField] private Transform _muzzlePoint;
    
    private IPoolable _temp;
    private IPoolService _poolService;
    
    public override void StartAttack()
    {
        if(_poolService == null)
        {
            _poolService = ServiceLocator.Get<IPoolService>();
        }
        _temp = _poolService.Take(_projectilePrefab.gameObject);
        _temp.GameObject.transform.position = _muzzlePoint.position;
        _temp.GameObject.transform.rotation = _muzzlePoint.rotation;

        if (!_temp.GameObject.TryGetComponent(out MonsterProjectile projectile)) return;
        
        projectile.Damage = _monsterData.Damage;
    }
}
