using UnityEngine;

public class OnionRushAttack : AttackBase
{
    [SerializeField] private float _waitRushTime;
    
    // ---------- Public Method ----------
    
    public override void StartAttack()
    {
        IsAttacking = true;

        IDelayService DelayService = ServiceLocator.Get<IDelayService>();

        DelayService.Run(_waitRushTime, () =>
        {
            
        });
    }
}
