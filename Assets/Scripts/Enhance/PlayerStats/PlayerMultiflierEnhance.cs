using UnityEngine;

[CreateAssetMenu(fileName = "Multiflier", menuName = "Scriptable Objects/Enhance/Stat/Player/Multiflier")]
public class PlayerMultiflierEnhance : PlayerStatEnhance
{
    [Header("체력 곱연산")][SerializeField] private float _health = 1.0f;
    [Header("이동 속도 곱연산")][SerializeField] private float _speed = 1.0f;

    public override void Apply(EnhanceContext context)
    {
        context.PlayerData.MaxHealth.Value = (int)(_health * context.PlayerData.MaxHealth.Value);
        context.PlayerData.CurrentHealth.Value = (int)(_health * context.PlayerData.CurrentHealth.Value);
        context.PlayerData.Speed *= _speed;
    }

    public override void Remove(EnhanceContext context)
    {
        context.PlayerData.MaxHealth.Value = (int)(_health / context.PlayerData.MaxHealth.Value);
        context.PlayerData.CurrentHealth.Value = (int)(_health / context.PlayerData.CurrentHealth.Value);
        context.PlayerData.Speed /= _speed;
    }
}
