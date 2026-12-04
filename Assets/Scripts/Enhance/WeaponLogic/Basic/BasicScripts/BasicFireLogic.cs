using UnityEngine;

[CreateAssetMenu(fileName = "BasicFireLogic", menuName = "Scriptable Objects/Basic/Fire")]
public class BasicFireLogic : FireLogicEnhance
{
    private IPoolable _temp;
    public override void Fire(Transform muzzlePoint, bool isSecond, GameObject prefab)
    {
        IPoolService poolService = ServiceLocator.Get<IPoolService>();
        _temp = poolService.Take(prefab);
        if (isSecond) SetSecondCreated(_temp); 
        _temp.GameObject.transform.SetPositionAndRotation(muzzlePoint.position, muzzlePoint.rotation);
    }

    public override void Apply(EnhanceContext context)
    {
        context.WeaponData.OnFired.AddListener(Fire);
    }

    public override void Remove(EnhanceContext context)
    {
        context.WeaponData.OnFired.RemoveListener(Fire);
    }
}
