using UnityEngine;

[CreateAssetMenu(fileName = "Addition", menuName = "Scriptable Objects/Enhance/Stat/Player/Addition")]
public sealed class PlayerAdditionEnhance : PlayerStatEnhance
{
    [Header("체력 변화량")][SerializeField] private int _health;
    [Header("이동 속도 변화량")][SerializeField] private float _speed;
    [Header("부활 횟수 추가량")][SerializeField] private int _reviveCount;

    public override void Apply(EnhanceContext context)
    {
        context.PlayerData.MaxHealth.Value += _health;
        context.PlayerData.CurrentHealth.Value += _health;
        context.PlayerData.Speed += _speed;
        context.PlayerData.ReviveCount.Value += _reviveCount;
    }

    public override void Remove(EnhanceContext context)
    {
        context.PlayerData.MaxHealth.Value -= _health;
        context.PlayerData.CurrentHealth.Value -= _health;
        context.PlayerData.Speed -= _speed;
        context.PlayerData.ReviveCount.Value -= _reviveCount;
    }
}
