using UnityEngine;

public class BurgerAttack : AttackBase
{
    [SerializeField] private BurgerProjectile _projectilePrefab;
    [SerializeField] private Transform _muzzlePoint;

    private IPoolable _temp;
    
    public override void StartAttack()
    {
       
    }
}
