using UnityEngine;

public abstract class WeaponStatEnhance : EnhanceBase
{
    [Header("공격력")][SerializeField] protected float _attackValue;
    [Header("공격 속도")][Range(0, 1)][SerializeField] protected float _attackSpeed;
    [Header("치명타 확률")][Range(0, 1)][SerializeField] protected float _critRate;
    [Header("치명타 대미지")][Range(0, 1)][SerializeField] protected float _critDamage;
}
