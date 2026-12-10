using System;
using UnityEngine;

[CreateAssetMenu(fileName = "HealthBonus", menuName = "Scriptable Objects/Enhance/Calculate/HealthBonus")]
public class FullHealthBonusLogic : CalculateLogicEnhance
{
    [Header("대미지 배율")][Range(1.1f, 2.0f)][SerializeField] private float _damageRate;

    public override void Calculate(DamageContext context, PlayerData playerData, WeaponData weaponData)
    {
        if (playerData.CurrentHealth.Value == playerData.MaxHealth.Value) context.AddMultiflier(_damageRate);
    }

    public override void Apply(EnhanceContext context)
    {
        throw new System.NotImplementedException();
    }

    public override void Remove(EnhanceContext context)
    {
        throw new System.NotImplementedException();
    }
}
