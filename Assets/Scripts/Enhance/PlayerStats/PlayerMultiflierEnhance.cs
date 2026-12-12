using UnityEngine;

[CreateAssetMenu(fileName = "Multiflier", menuName = "Scriptable Objects/Enhance/Stat/Player/Multiflier")]
public class PlayerMultiflierEnhance : PlayerStatEnhance
{
    [Header("체력 곱연산")][SerializeField] private float _health = 1.0f;
    [Header("이동 속도 곱연산")][SerializeField] private float _speed = 1.0f;

    public override void Apply(EnhanceContext context)
    {
        PlayerData data = context.PlayerData;
        context.PlayerData.MaxHealth.Value = Mathf.RoundToInt(data.MaxHealth.Value * _health);
        context.PlayerData.CurrentHealth.Value = Mathf.RoundToInt(data.CurrentHealth.Value * _health);
        context.PlayerData.Speed *= _speed;
    }

    public override void Remove(EnhanceContext context)
    {
        PlayerData data = context.PlayerData;
        data.MaxHealth.Value = Mathf.RoundToInt(data.MaxHealth.Value / _health);
        data.CurrentHealth.Value = Mathf.RoundToInt(data.CurrentHealth.Value / _health);
        context.PlayerData.Speed /= _speed;
    }
}
