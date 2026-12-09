using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class WeaponData : MonoBehaviour
{
    [Header("무기 이름")]
    [field: SerializeField] public string Name { get; set; }

    [Header("무기 공격력")]
    [field: SerializeField] public float AttackValue { get; set; }

    [Header("무기 공격 속도")]
    [SerializeField] public ObservableProperty<float> AttackSpeed = new(0.0f);

    [Header("치명 확률")]
    [field: SerializeField] public float CritRate { get; set; }

    [Header("치명 배율")]
    [field:SerializeField] public float CritDamage { get; set; }

    [Header("사격 시 이벤트")]
    public UnityEvent<Transform, bool, GameObject> OnFired;

    [Header("강화 적용 사격 이벤트")]
    public UnityEvent<Transform, WeaponData> OnLateFire;

    [Header("현재 공격하고 있는 적들")]
    [SerializeReference] public Dictionary<DamageTypeSO, HashSet<IDamageable>> CurrentTargets = new();

    [Header("현재 메인 타겟")]
    [SerializeField] public MonsterController CurrentTarget;

    [Header("탄환 프리팹")]
    [field:SerializeField] public GameObject Prefab { get; private set; }

    [Header("투사체 데이터")]
    [SerializeField] public ProjectileData ProjectileData;
}
