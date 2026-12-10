using UnityEngine;

[CreateAssetMenu(fileName = "DrainLogicEnhance", menuName = "Scriptable Objects/Enhance/Attack/DrainLogicEnhance")]
public sealed class DrainAttackLogic : AttackLogicEnhance
{

    [Header("흡혈 비율")]
    [SerializeField] private float _drainRate;

    public override void Attack(IDamageable damageable, WeaponData weaponData, DamageContext context)
    {
        ServiceLocator.Get<PlayerData>().CurrentHealth.Value += (int)(context.Calculate() * _drainRate);
    }

    public override void Apply(EnhanceContext context)
    {
        context.ProjectileData.OnAttacked.AddListener(Attack);
    }

    public override void Remove(EnhanceContext context)
    {
        context.ProjectileData.OnAttacked.RemoveListener(Attack);
    }
}
