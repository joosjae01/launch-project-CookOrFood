using UnityEngine;

[CreateAssetMenu(fileName = "MultiShotLogicEnhance", menuName = "Scriptable Objects/Enhance/Fire/MultiShotLogicEnhance")]
public sealed class MultiShotLogic : FireLogicEnhance
{
    [SerializeField] private float _offset;
    [SerializeField] private int _count;

    private IPoolable _temp;

    public override void Fire(Transform muzzlePoint, bool isSecond, GameObject prefab)
    {
        float first = -(_offset * (_count - 1)) * 0.5f;
        Vector3 right = muzzlePoint.right;

        IPoolService poolService = ServiceLocator.Get<IPoolService>();
        
        for(int i = 0; i < _count; i++)
        {
            _temp = poolService.Take(prefab);
            if (isSecond) SetSecondCreated(_temp);
            Vector3 position = muzzlePoint.position + right * (first + _offset * i);
            _temp.GameObject.transform.SetPositionAndRotation(position, muzzlePoint.rotation);
        }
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
