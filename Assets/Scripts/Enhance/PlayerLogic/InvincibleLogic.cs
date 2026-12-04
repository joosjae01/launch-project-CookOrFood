using UnityEngine;

[CreateAssetMenu(fileName = "Invincible", menuName = "Scriptable Objects/Enhance/Player/Invincible")]
public class InvincibleLogic : PlayerUpdateEnhance
{
    [Header("무적 길이")]
    [SerializeField] private float _duration;
    [SerializeField] private GameObject _vfx;

    public override void Perform(PlayerData data)
    {
        IDelayService delayService = ServiceLocator.Get<IDelayService>();
        IEffectService effectService = ServiceLocator.Get<IEffectService>();

        effectService.PlayAura(_vfx, data.transform);
        data.IsInvincible.Value = true;
        Debug.Log("무적");
        delayService.Run(_duration, () =>
        {
            data.IsInvincible.Value = false;
            effectService.StopAura(_vfx, data.transform);
            Debug.Log("무적 끝");
        });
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
