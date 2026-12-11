using UnityEngine;

[CreateAssetMenu(fileName = "Multiflier", menuName = "Scriptable Objects/Enhance/Stat/Weapon/Multiflier")]
public sealed class WeaponMultiflier : WeaponStatEnhance
{
    [SerializeField] private float _attackValueRatio = 1.0f;
    [SerializeField] private float _attackSpeedRatio = 1.0f;
    [SerializeField] private float _critRateRatio = 1.0f;
    [SerializeField] private float _critDamageRatio = 1.0f;

    public override void Apply(EnhanceContext context)
    {
        context.WeaponData.AttackValue *= _attackValueRatio;
        context.WeaponData.AttackSpeed.Value *= _attackSpeedRatio;
        context.WeaponData.CritRate *= _critRateRatio;
        context.WeaponData.CritDamage *= _critDamageRatio;
    }

    public override void Remove(EnhanceContext context)
    {
        context.WeaponData.AttackValue /= _attackValueRatio;
        context.WeaponData.AttackSpeed.Value /= _attackSpeedRatio;
        context.WeaponData.CritRate /= _critRateRatio;
        context.WeaponData.CritDamage /= _critDamageRatio;
    }
}
