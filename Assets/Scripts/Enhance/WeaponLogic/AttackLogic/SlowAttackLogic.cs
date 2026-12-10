using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SlowLogicEnhance", menuName = "Scriptable Objects/Enhance/Attack/SlowLogicEnhance")]
public sealed class SlowAttackLogic : AttackLogicEnhance
{
    [Header("둔화 데미지 타입")]
    [SerializeField] private DamageTypeSO _damageType;

    [Header("둔화 시간")]
    [SerializeField] private float _time;

    [Header("둔화율")]
    [SerializeField] private float _slowRate;

    [Header("VFX 프리팹")]
    [SerializeField] private GameObject _vfx;
    

    public override void Attack(IDamageable damageable, WeaponData weaponData, DamageContext context)
    {
        CheckHashSet(weaponData);
        if (weaponData.CurrentTargets[_damageType].Contains(damageable)) return;

        IDelayService delayService = ServiceLocator.Get<IDelayService>();

        MonsterData monsterData = damageable.GameObject.GetComponent<MonsterController>().Data;
        
        monsterData.SetSpeedData(monsterData.Speed * _slowRate);

        ServiceLocator.Get<IEffectService>().PlayAura(_vfx, damageable.GameObject.transform);
        delayService.Run(_time, () =>
        {
            monsterData.SetSpeedData(monsterData.Speed / _slowRate);
            ServiceLocator.Get<IEffectService>().StopAura(_vfx, damageable.GameObject.transform);
        });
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
