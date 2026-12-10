using UnityEngine;

[CreateAssetMenu(fileName = "BasicAttackLogic", menuName = "Scriptable Objects/Basic/Attack")]
public class BasicAttackLogic : AttackLogicEnhance
{
    public override void Attack(IDamageable damageable, WeaponData weaponData, DamageContext context)
    {
        damageable.TakeDamage(context.Calculate());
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
