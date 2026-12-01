using UnityEngine;

public abstract class LateFireLogicEnhance : EnhanceBase
{
    public abstract void LateFire(Transform muzzlePoint, WeaponData weaponData);
    protected void SetSecondCreated(IPoolable poolable)
    {
        poolable.GameObject.GetComponent<ProjectileController>().ActiveSecondCreated();
    }
}
