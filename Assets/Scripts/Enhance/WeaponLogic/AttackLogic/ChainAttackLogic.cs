using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ChainLightningEnhance", menuName = "Scriptable Objects/Enhance/Attack/ChainLightningEnhance")]
public class ChainAttackLogic : AttackLogicEnhance
{
    [Header("주변 적 탐지 범위")]
    [SerializeField] private float _radius;

    [Header("대미지 배율")]
    [SerializeField] private float _damageRate;

    [Header("적 레이어 마스크")]
    [SerializeField] private LayerMask _enemyLayer;

    [Header("대미지 종류")]
    [SerializeField] private DamageTypeSO _damageType;

    [Header("VFX 프리팹")]
    [SerializeField] private GameObject _vfx;

    public override void Apply(EnhanceContext context)
    {
        context.ProjectileData.OnAttacked.AddListener(Attack);
    }

    public override void Remove(EnhanceContext context)
    {
        context.ProjectileData.OnAttacked.RemoveListener(Attack);
    }

    public override void Attack(IDamageable damageable, WeaponData weaponData, DamageContext context)
    {
        CheckHashSet(weaponData);
        weaponData.CurrentTargets[_damageType].Add(damageable);
        ServiceLocator.Get<IEffectService>().PlayInstantVFX(_vfx, damageable.GameObject.transform.position);
        ChainLightning(damageable, weaponData, context);
    }

    private void ChainLightning(IDamageable target, WeaponData weaponData, DamageContext context)
    {
        IDamageable temp = null;
        IDamageable nearest = null;
        Collider[] other = Physics.OverlapSphere(target.GameObject.transform.position, _radius, _enemyLayer);

        float minDist = int.MaxValue;

        for(int i = 0; i < other.Length; i++)
        {
            other[i].TryGetComponent<IDamageable>(out temp);
            if (temp == null) continue;
            if (weaponData.CurrentTargets[_damageType].Contains(temp)) continue;

            float currDist = Vector3.Distance(target.GameObject.transform.position, temp.GameObject.transform.position);

            if(Mathf.Min(minDist, currDist) == currDist)
            {
                minDist = currDist;
                nearest = temp;
            }
        }
        
        if(nearest != null)
        {
            ServiceLocator.Get<IEffectService>().PlayInstantVFX(_vfx, nearest.GameObject.transform.position);
            weaponData.CurrentTargets[_damageType].Add(nearest);
            ChainLightning(nearest, weaponData, context);
        }
        else
        {
            foreach (IDamageable enemy in weaponData.CurrentTargets[_damageType])
            {
                enemy.TakeDamage(context.Calculate() * _damageRate);
            }

            weaponData.CurrentTargets[_damageType].Clear();
        }
    }

    private void CheckHashSet(WeaponData weaponData)
    {
        if (!weaponData.CurrentTargets.ContainsKey(_damageType))
        {
            HashSet<IDamageable> damageableSet = new();
            weaponData.CurrentTargets.Add(_damageType, damageableSet);
        }
    }
}
