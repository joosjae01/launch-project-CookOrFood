using UnityEngine;

[CreateAssetMenu(fileName = "Rage", menuName = "Scriptable Objects/Enhance/Player/Rage")]
public class RageLogic : PlayerUpdateEnhance
{
    [Header("체력 비율")]
    [SerializeField] private float _ratio;

    [Header("상승할 공격력")]
    [SerializeField] private float _rate;

    public override void Perform(PlayerData data)
    {
        
    }

    public override void Apply(EnhanceContext context)
    {
        context.PlayerController.SetUpdateEnhance(this);
    }

    public override void Remove(EnhanceContext context)
    {
        context.PlayerController.RemoveUpdateEnhance(this);
    }
}
