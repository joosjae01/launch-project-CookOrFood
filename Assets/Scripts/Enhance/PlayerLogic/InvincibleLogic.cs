using UnityEngine;

public class InvincibleLogic : PlayerUpdateEnhance
{
    [Header("무적 길이")]
    [SerializeField] private float _duration;

    public override void Perform(PlayerData data)
    {
        IDelayService delayService = ServiceLocator.Get<IDelayService>();
        
        data.IsInvincible.Value = true;
        delayService.Run(_duration, () =>
        {
            data.IsInvincible.Value = false;
        });
    }
}
