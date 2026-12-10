using UnityEngine;

[CreateAssetMenu(fileName = "RageEnhance", menuName = "Scriptable Objects/Enhance/Calculate/RageEnhance")]
public class RageEnhanceLogic : CalculateLogicEnhance
{
    [Header("대미지 상승량")][Range(0.01f, 0.1f)][SerializeField] private float _damage;

    public override void Calculate(DamageContext context, PlayerData playerData, WeaponData weaponData)
    {
        float result = 0.0f;
        float healthRate = 1.0f - (playerData.CurrentHealth.Value / playerData.MaxHealth.Value);
        result = healthRate * _damage;
        context.AddAddition(result);
    }

    public override void Apply(EnhanceContext context)
    {
        context.ProjectileData.OnCalculated.AddListener(Calculate);
    }

    public override void Remove(EnhanceContext context)
    {
        context.ProjectileData.OnCalculated.RemoveListener(Calculate);
    }
}
