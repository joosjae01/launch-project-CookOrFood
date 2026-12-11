using UnityEngine;

[CreateAssetMenu(fileName = "TrueDamageEnhance", menuName = "Scriptable Objects/Enhance/Calculate/TrueDamageEnhance")]
public class TrueDamageEnhanceLogic : CalculateLogicEnhance
{
    [Header("추가 대미지 증가량")][SerializeField] private float _amount;
    public override void Apply(EnhanceContext context)
    {
        context.ProjectileData.OnCalculated.AddListener(Calculate);
    }

    public override void Calculate(DamageContext context, PlayerData playerData, WeaponData weaponData)
    {
        context.AddExtra(_amount);
    }

    public override void Remove(EnhanceContext context)
    {
        context.ProjectileData.OnCalculated.RemoveListener(Calculate);
    }
}
