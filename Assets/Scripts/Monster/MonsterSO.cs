using UnityEngine;

[CreateAssetMenu(fileName = "MonsterSO", menuName = "Scriptable Objects/MonsterSO")]
public class MonsterSO : ScriptableObject
{
    public string Name;
    public float Damage;
    public float Speed;
    public float AttackRange;
    public float AttackCoolTime;
    public float MaxHealth;
}
