using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "DotLogicEnhance", menuName = "Scriptable Objects/Enhance/Attack/DotLogicEnhance")]
public sealed class DotAttackLogic : AttackLogicEnhance
{
    [Header("대미지 배율")]
    [SerializeField] private float _damageRate;

    [Header("효과 지속 시간")]
    [SerializeField] private float _duration;

    [Header("대미지 주기")]
    [SerializeField] private float _interval;

    [Header("대미지 종류")]
    [SerializeField] private DamageTypeSO _damageType;

    [Header("이펙트 프리팹")]
    [SerializeField] private GameObject _effectPrefab;

    public override void Attack(IDamageable damageable, WeaponData weaponData, DamageContext context)
    {
        CheckHashSet(weaponData);
        if (weaponData.CurrentTargets[_damageType].Contains(damageable)) return;
        weaponData.StartCoroutine(DotRoutine(damageable, weaponData, context));
    }

    private IEnumerator DotRoutine(IDamageable target, WeaponData weaponData, DamageContext context)
    {
        IEffectService effectService = ServiceLocator.Get<IEffectService>();
        weaponData.CurrentTargets[_damageType].Add(target);

        float elapsed = 0;

        effectService.PlayAura(_effectPrefab, target.GameObject.transform);

        while (elapsed < _duration)
        {
            target.TakeDamage(_damageRate * context.Calculate());
            yield return WaitCache.GetWait(_interval);
            elapsed += _interval;
        }

        effectService.StopAura(_effectPrefab, target.GameObject.transform);
        weaponData.CurrentTargets[_damageType].Remove(target);
    }

    private void CheckHashSet(WeaponData weaponData)
    {
        if (!weaponData.CurrentTargets.ContainsKey(_damageType))
        {
            HashSet<IDamageable> damageableSet = new();
            weaponData.CurrentTargets.Add(_damageType, damageableSet);
        }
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