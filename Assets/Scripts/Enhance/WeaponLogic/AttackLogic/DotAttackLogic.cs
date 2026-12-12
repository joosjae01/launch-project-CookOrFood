using System.Collections;
using System.Collections.Generic;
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
        Transform targetTransform = target.GameObject.transform;
        StageManager stageManager = StageManager.Instance;

        weaponData.CurrentTargets[_damageType].Add(target);
        effectService.PlayAura(_effectPrefab, targetTransform);

        bool exited = false;
        void OnExited() => exited = true;
        stageManager.OnExited += OnExited;

        float elapsed = 0f;
        float tickTimer = 0f;

        while (elapsed < _duration && !exited && target.GameObject.activeInHierarchy)
        {
            if (tickTimer <= 0f)
            {
                target.TakeDamage(_damageRate * context.Calculate());
                tickTimer = _interval;
            }

            yield return null;
            elapsed += Time.deltaTime;
            tickTimer -= Time.deltaTime;
        }

        stageManager.OnExited -= OnExited;
        effectService.StopAura(_effectPrefab, targetTransform);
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