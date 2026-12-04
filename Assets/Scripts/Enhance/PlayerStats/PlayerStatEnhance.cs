using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatEnhance", menuName = "Scriptable Objects/Enhance/Stat/Player")]
public sealed class PlayerStatEnhance : EnhanceBase
{
    [Header("체력 변화량")]
    public int HealthAmount;

    [Header("이동 속도 변화량")]
    public float SpeedAmount;

    public override void Apply(EnhanceContext context)
    {
        context.PlayerData.MaxHealth.Value += HealthAmount;
        context.PlayerData.CurrentHealth.Value += HealthAmount;
        context.PlayerData.Speed += SpeedAmount;
    }

    public override void Remove(EnhanceContext context)
    {
        context.PlayerData.MaxHealth.Value -= HealthAmount;
        context.PlayerData.CurrentHealth.Value -= HealthAmount;
        context.PlayerData.Speed -= SpeedAmount;
    }
}
