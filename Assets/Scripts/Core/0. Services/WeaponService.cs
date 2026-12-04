using UnityEngine;

public class WeaponService : IWeaponService
{
    private WeaponController _controller;

    public WeaponService(WeaponController controller)
    {
        _controller = controller;
    }

    public void AttackBasic(Transform muzzlePoint)
    {
        
    }

    public void AttackOrigin(Transform muzzlePoint)
    {
        
    }
}
