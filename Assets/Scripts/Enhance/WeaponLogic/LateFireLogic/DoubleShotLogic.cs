using UnityEngine;

[CreateAssetMenu(fileName = "DoubleShotLogicEnhance", menuName = "Scriptable Objects/Enhance/LateFire/DoubleShotLogicEnhance")]
public class DoubleShotLogic : LateFireLogicEnhance
{
    [Header("Spawn Delay")]
    [SerializeField] private float _delay;
    
    public override void LateFire(Transform muzzlePoint, WeaponData weaponData)
    {
        ServiceLocator.Get<IDelayService>().Run(_delay, () =>
        {
            ServiceLocator.Get<PlayerController>().transform.LookAt(weaponData.CurrentTarget.transform.position);
            weaponData.OnFired?.Invoke(muzzlePoint, false, weaponData.Prefab);
        });
    }

    public override void Apply(EnhanceContext context)
    {
        context.WeaponData.OnLateFire.AddListener(LateFire);
    }

    public override void Remove(EnhanceContext context)
    {
        context.WeaponData.OnLateFire.RemoveListener(LateFire);
    }
}
