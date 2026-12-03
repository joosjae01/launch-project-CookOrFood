using UnityEngine;

[CreateAssetMenu(fileName = "DrainLogicEnhance", menuName = "Scriptable Objects/Enhance/Attack/DrainLogicEnhance")]
public sealed class DrainAttackLogic : AttackLogicEnhance
{

    [Header("흡혈 비율")]
    [SerializeField] private float _drainRate;

    public override void Attack(IDamageable damageable, WeaponData weaponData)
    {
        GameManager.Instance.CurrentPlayerData.CurrentHealth.Value += (int)(weaponData.AttackValue * _drainRate);
    }
}
