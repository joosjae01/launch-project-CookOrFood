using UnityEngine;

[CreateAssetMenu(fileName = "SplitLogicEnhance", menuName = "Scriptable Objects/Enhance/Block/SplitLogicEnhance")]
public sealed class SplitLogic : BlockLogicEnhance
{
    [Header("기본 공격 로직")]
    [SerializeField] private BasicFireLogic _basicFire;

    [Header("생성 각도")]
    [SerializeField] private float _angle;

    [Header("생성 오프셋")]
    [SerializeField] private float _offset;

    public override void Block(Transform hit, WeaponData weaponData)
    {
        hit.position = hit.position + hit.forward * _offset * -1.0f;

        hit.Rotate(Vector3.up, _angle);
        _basicFire.Fire(hit, true, weaponData.Prefab);

        hit.Rotate(Vector3.up, _angle * -2.0f);
        _basicFire.Fire(hit, true, weaponData.Prefab);
    }

    public override void Apply(EnhanceContext context)
    {
        context.ProjectileData.OnBlocked.AddListener(Block);
    }

    public override void Remove(EnhanceContext context)
    {
        context.ProjectileData.OnBlocked.RemoveListener(Block);
    }
}
