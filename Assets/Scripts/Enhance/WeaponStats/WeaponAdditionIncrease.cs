using UnityEngine;

[CreateAssetMenu(fileName = "Addition", menuName = "Scriptable Objects/Enhance/Stat/Weapon/Addition")]
public sealed class WeaponAdditionIncrease : WeaponStatEnhance
{
    public override void Apply(EnhanceContext context)
    {
        context.WeaponData.AttackValue += _attackValue;
        context.WeaponData.AttackSpeed.Value += _attackSpeed;
        context.WeaponData.CritRate += _critRate;
        context.WeaponData.CritDamage += _critDamage;
    }

    public override void Remove(EnhanceContext context)
    {
        context.WeaponData.AttackValue -= _attackValue;
        context.WeaponData.AttackSpeed.Value -= _attackSpeed;
        context.WeaponData.CritRate -= _critRate;
        context.WeaponData.CritDamage -= _critDamage;
    }
}
