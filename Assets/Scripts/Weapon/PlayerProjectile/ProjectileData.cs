using System;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "ProjectileData", menuName = "Scriptable Objects/ProjectileData")]
public class ProjectileData : ScriptableObject
{
    [Header("투사체 이동 속도")]
    public float MoveSpeed;

    [Header("투사체 생존 시간")]
    public float LifeTime;


    [Header("이동")] public UnityEvent<ProjectileController, float> OnMoved;
    [Header("벽과 충돌")] public UnityEvent<Transform, WeaponData> OnBlocked;
    [Header("적과 충돌")] public UnityEvent<IDamageable, WeaponData, DamageContext> OnAttacked;
    [Header("대미지 계산시")] public UnityEvent<DamageContext, PlayerData,WeaponData> OnCalculated;

    public void Move(ProjectileController projectile, float speed) => OnMoved?.Invoke(projectile, speed);
    public void Block(Transform hit, WeaponData weaponData) => OnBlocked?.Invoke(hit, weaponData);
    public void Attack(IDamageable damageable, WeaponData weaponData, DamageContext context) => OnAttacked?.Invoke(damageable, weaponData,context);
    public void Calculate(DamageContext context, PlayerData playerData, WeaponData weaponData) => OnCalculated?.Invoke(context, playerData, weaponData);
    
    public void Init()
    {
        OnMoved = null;
        OnBlocked = null;
        OnAttacked = null;
    }
}
