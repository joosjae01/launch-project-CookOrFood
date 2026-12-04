using UnityEngine;

[CreateAssetMenu(fileName = "SplitShotLogicEnhance", menuName = "Scriptable Objects/Enhance/Fire/SplitShotLogicEnhance")]
public class SplitShotLogic : LateFireLogicEnhance
{
    [Header("생성 각도")]
    [SerializeField] private float _angle;

    public override void LateFire(Transform muzzlePoint, WeaponData weaponData)
    {
        muzzlePoint.Rotate(Vector3.up, _angle, Space.Self);
        weaponData.OnFired?.Invoke(muzzlePoint, false, weaponData.Prefab);

        muzzlePoint.Rotate(Vector3.up, _angle * -2.0f, Space.Self);
        weaponData.OnFired?.Invoke(muzzlePoint, false, weaponData.Prefab);

        muzzlePoint.Rotate(Vector3.up, _angle, Space.Self);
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
