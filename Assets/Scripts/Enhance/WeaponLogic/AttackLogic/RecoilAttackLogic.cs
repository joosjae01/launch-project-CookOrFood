using System.Collections.Generic;
using UnityEngine;

public sealed class RecoilAttackLogic : AttackLogicEnhance
{
    [Header("기본 공격 로직")]
    [SerializeField] private BasicFireLogic _basicFire;

    [Header("전파 될 사거리")]
    [SerializeField] private float _range;

    
    public override void Attack(IDamageable damageable, WeaponData weaponData, DamageContext context)
    {
        foreach(MonsterController monster in ServiceLocator.Get<IMonsterService>().GetList())
        {
            if(Vector3.SqrMagnitude(damageable.GameObject.transform.position - monster.transform.position) <= _range * _range)
            {
                
            }
        }
    }

    private void Recoil(MonsterController target, List<MonsterController> list)
    {
        foreach (MonsterController monster in list)
        {
            if (Vector3.SqrMagnitude(target.transform.position - monster.transform.position) <= _range * _range && monster != target)
            {
                list.Remove(monster);
                //화살 발사
            }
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
