using UnityEngine;


[CreateAssetMenu(fileName = "GuidedLogicEnhance", menuName = "Scriptable Objects/Enhance/Move/GuidedLogicEnhance")]
public sealed class GuidedLogic : MoveLogicEnhance
{
    public override void Move(ProjectileController projectile, float moveSpeed)
    {
        if (projectile.WeaponData.CurrentTarget== null) return;
        Vector3 MoveTo = projectile.WeaponData.CurrentTarget.transform.position - projectile.transform.position;
        MoveTo.y = 0.0f;
        MoveTo = MoveTo.normalized;
        projectile.transform.Translate(MoveTo * moveSpeed * Time.deltaTime, Space.World);
    }

    public override void Apply(EnhanceContext context)
    {
        context.ProjectileData.OnMoved.AddListener(Move);
    }

    public override void Remove(EnhanceContext context)
    {
        context.ProjectileData.OnMoved.RemoveListener(Move);
    }
}